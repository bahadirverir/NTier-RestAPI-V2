using System.Security.Claims;
using System.Text;
using AutoMapper;
using Entities.DataTransferObjects;
using Entities.ErrorModel;
using Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Presentation.ActionFilters;
using Presentation.Infrastructure;
using Repositories.Abstract;
using Services.EmailService;
using Services.JwtService;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly IJwtHandlerService _jwtHandler;
        private readonly IEmailSender _emailSender;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IEmailTemplateService _emailTemplateService;
       
        public AuthController(UserManager<AppUser> userManager, IMapper mapper, IJwtHandlerService jwtHandler, 
            IEmailSender emailSender, IRefreshTokenRepository refreshTokenRepository, IEmailTemplateService emailTemplateService)
        {
            _userManager = userManager;
            _mapper = mapper;
            _jwtHandler = jwtHandler;
            _emailSender = emailSender;
            _refreshTokenRepository = refreshTokenRepository;
            _emailTemplateService = emailTemplateService;
        }

        [UnprocessableEntityFilter]
        [HttpPost("Register")]
        public async Task<IActionResult> RegisterUser([FromBody] UserForRegistrationDto dto)
        {
            // 1) Gelen DTO'yu AppUser nesnesine haritala
            var user = _mapper.Map<AppUser>(dto);
            
            // 2) Kullanıcıyı veritabanında oluştur
            var identityResult = await _userManager.CreateAsync(user, dto.Password!);

            // 3) Kullanıcı oluşturma işlemi başarısız olursa hata döndür
            if (!identityResult.Succeeded)
                return UnprocessableEntity(identityResult.ToErrorDetails());

            // 4) Email doğrulama token'ı oluştur
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var tokenBytes = Encoding.UTF8.GetBytes(token);
            var encodedToken = WebEncoders.Base64UrlEncode(tokenBytes);

            // 5) Email doğrulama linki için parametreleri hazırla
            var param = new Dictionary<string, string?>
            {
                { "token", encodedToken },
                { "email", dto.Email }
            };

            // 6) Geri arama (callback) URL'ini oluştur
            var callbackUrl = QueryHelpers.AddQueryString(
                $"{Request.Scheme}://{Request.Host}/api/Auth/ConfirmEmail", param);

            // 7) Template parametreleri hazırla
            var parameters = new Dictionary<string, string>
            {
                { "UserName", dto.UserName! },
                { "ConfirmationLink", callbackUrl },
                { "Token", encodedToken }
            };
            
            // 8) HTML body oluştur
            var htmlBody = await _emailTemplateService
                .RenderTemplateAsync("EmailConfirmationRequest.html", parameters);
            
            // 9) Email doğrulama email'ini gönder
            var message = new Message(new[] { user.Email! },
                "Confirm Your Email Address", htmlBody, null);
            
            await _emailSender.SendEmailAsync(message);
            
            // 10) Kullanıcıya "User" rolünü ata
            await _userManager.AddToRoleAsync(user, "User");

            // 11) Başarılı kayıt mesajı döndür
            return StatusCode(StatusCodes.Status201Created, new
            {
                StatusCode = 201,
                Message = "Registration is successful. Please confirm your email."
            });
        }

        [UnprocessableEntityFilter]
        [HttpPost("Authenticate")]
        public async Task<IActionResult> Authenticate([FromBody] UserForAuthenticationDto userForAuthentication)
        {
            // 1) Email adresine göre kullanıcıyı bul
            var user = await _userManager.FindByEmailAsync(userForAuthentication.Email!);
            if (user is null)
                return Unauthorized(new AuthResponseDto{ ErrorMessage = "Invalid Authentication" });
            
            // 2) Kullanıcı hesabı kilitli mi kontrol et
            if (await _userManager.IsLockedOutAsync(user))
                return Unauthorized(new AuthResponseDto{ ErrorMessage = "User account locked out." });
            
            // 3) Email adresinin doğrulanıp doğrulanmadığını kontrol et
            if (!await _userManager.IsEmailConfirmedAsync(user))
                return Unauthorized(new AuthResponseDto{ ErrorMessage = "Email not confirmed" });
            
            // 4) Parolanın doğru olup olmadığını kontrol et
            if (!await _userManager.CheckPasswordAsync(user, userForAuthentication.Password!))
            {
                // 4a) Başarısız giriş denemesini kaydet
                await _userManager.AccessFailedAsync(user);

                // 4b) Hesap kilitlendiyse kullanıcıya email gönder
                if (await _userManager.IsLockedOutAsync(user))
                {
                    // 4b.1) Template parametreleri
                    var parameters = new Dictionary<string, string>
                    {
                        { "UserName", user.UserName ?? user.Email! },
                    };
                    
                    // 4b.2) HTML body oluştur
                    var htmlBody = await _emailTemplateService.RenderTemplateAsync(
                        "AccountLocked.html", parameters );
                    
                    // 4b.3) Hesap kilitlenme email'i gönder
                    var message = new Message([user.Email!], "Your Account Has Been Locked", htmlBody, null);
                    await _emailSender.SendEmailAsync(message);

                    // 4b.4) Güvenlik: tüm refresh token’ları iptal et
                    await _refreshTokenRepository.RevokeAllUserTokensAsync(user.Id);
                    await _refreshTokenRepository.SaveAsync();
                    
                    // 4b.5) Hesap kilitlenme hatası döndür
                    return Unauthorized(new AuthResponseDto{ ErrorMessage = "Account is locked out." });
                }
                // 4c) Geçersiz kimlik doğrulama hatası döndür
                return Unauthorized(new AuthResponseDto{ ErrorMessage = "Invalid Authentication" });
            }

            // 5) 2FA aktif mi kontrol et
            if (await _userManager.GetTwoFactorEnabledAsync(user))
            {
                // OTP gönder ve kullanıcıya mesaj dön
                return await GenerateOTPFor2Factor(user);
            }
            // 2FA aktif değilse devam et. Şuan Deaktif durumda! (Seed Data Hariç)

            // 6) Kullanıcının rollerini al
            var roles = await _userManager.GetRolesAsync(user);

            // 7) JWT oluştur
            var token = _jwtHandler.CreateToken(user, roles);

            // 8) Önceki refresh token'ları iptal et
            await _refreshTokenRepository.RevokeAllUserTokensAsync(user.Id);

            // 9) Refresh Token oluştur
            var refreshToken = _jwtHandler.GenerateRefreshToken(user.Id);
            await _refreshTokenRepository.CreateAsync(refreshToken);
            await _refreshTokenRepository.SaveAsync();

            // 10) Başarısız giriş denemesi sayısını sıfırla
            await _userManager.ResetAccessFailedCountAsync(user);

            // 11) Başarılı kimlik doğrulama ve token'ı döndür
            return Ok(new AuthResponseDto { IsAuthSuccesful = true, Token = token, RefreshToken = refreshToken.Token });
        }

        [UnprocessableEntityFilter]
        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto forgotPasswordDto)
        {
            // 1) Email adresine göre kullanıcıyı bul
            var user = await _userManager.FindByEmailAsync(forgotPasswordDto.Email!);
            if (user is null)
                return BadRequest(new ErrorDetails
                {
                    StatusCode = 400,
                    Message = "Bad Request" 
                });

            // 2) Parola sıfırlama token'ı oluştur
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // 3) Token'ı URL-uyumlu formatta encode et
            var tokenBytes = Encoding.UTF8.GetBytes(token);
            var encodedToken = WebEncoders.Base64UrlEncode(tokenBytes);

            // 4) Parola sıfırlama linki için parametreleri hazırla
            var param = new Dictionary<string, string?>
            {
                {"token", encodedToken },
                {"email", forgotPasswordDto.Email }
            };

            // 5) Geri arama (callback) URL'ini oluştur
            var callback = QueryHelpers.AddQueryString(forgotPasswordDto.ClientUri!, param);

            // 6) Template parametreleri
            var parameters = new Dictionary<string, string>
            {
                { "UserName", user.UserName ?? user.Email! },
                { "Token", encodedToken }
            };
            
            // 7) HTML body oluştur
            var htmlBody = await _emailTemplateService.RenderTemplateAsync(
                "ForgotPassword.html", parameters );

            // 8) Parola sıfırlama email'ini gönder
                var message = new Message(new[] { user.Email! },
                    "Reset Your Password", htmlBody, null );
            
            await _emailSender.SendEmailAsync(message);

            // 9) Başarılı yanıt döndür
            return Ok(new
            {
                StatusCode = 200,
                Message = "Password reset token has been sent to your email."
            });
        }

        [UnprocessableEntityFilter]
        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
        {
            // 1) Email adresine göre kullanıcıyı bul
            var user = await _userManager.FindByEmailAsync(resetPasswordDto.Email!);
            if (user is null)
                return BadRequest(new ErrorDetails
                {
                    StatusCode = 400,
                    Message = "Bad Request" 
                });

            // 2) Gelen token'ı decode et
            string decodedToken;
            try
            {
                var tokenBytes = WebEncoders.Base64UrlDecode(resetPasswordDto.Token!);
                decodedToken = Encoding.UTF8.GetString(tokenBytes);
            }
            catch
            {
                return BadRequest(new ErrorDetails { StatusCode = 400, Message = "Invalid token format." });
            }

            // 3) Parolayı sıfırla
            var result = await _userManager.ResetPasswordAsync(user, decodedToken, resetPasswordDto.Password!);

            // 4) Parola sıfırlama işlemi başarısız olursa hataları döndür
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description);
                return BadRequest(new { Errors = errors });
            }

            // 5) Kullanıcı kilidini varsa kaldır
            if (await _userManager.IsLockedOutAsync(user))
            { 
                await _userManager.SetLockoutEndDateAsync(user, null);
            }

            // 6) Eski refresh token'ları iptal et. Şifre çalınma durumuna karşı ek güvenlik sağlar.
            await _refreshTokenRepository.RevokeAllUserTokensAsync(user.Id);
            await _refreshTokenRepository.SaveAsync();

            // 7) Template parametreleri
            var parameters = new Dictionary<string, string>
            {
                { "UserName", user.UserName ?? user.Email! }
            };
            
            // 8) HTML body oluştur    
            var htmlBody = await _emailTemplateService.RenderTemplateAsync(
                "PasswordResetSuccess.html", parameters );
            
            // 9) Parola sıfırlama başarılı email'i gönder
            var message = new Message(new[] { user.Email! },
                "Your Password Has Been Reset", htmlBody, null );
            await _emailSender.SendEmailAsync(message);

            // 10) Başarılı yanıt döndür
            return Ok(new
            {
                StatusCode = 200,
                Message = "Password reset successful"
            });
        }
        
        [Authorize(Roles = "Admin, Manager, User")]
        [UnprocessableEntityFilter]
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
        {
            // 1) Kullanıcı bilgilerini Access token'dan al
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            
            // 2) Kullanıcı bulunamazsa hata döndür
            if (user is null)
                return BadRequest(new ErrorDetails
                {
                    StatusCode = 400,
                    Message = "Bad Request"
                });
            
            // 3) Parolayı değiştir
            var result = await _userManager.ChangePasswordAsync(user, changePasswordDto.CurrentPassword!, changePasswordDto.NewPassword!);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description);
                return BadRequest(new { Errors = errors });
            }

            // 4) Template parametreleri
            var parameters = new Dictionary<string, string>
            {
                { "UserName", user.UserName ?? user.Email! }
            };

            // 5) HTML body oluştur
            var htmlBody = await _emailTemplateService.RenderTemplateAsync(
                "PasswordChanged.html", parameters);

            // 6) Parola değişikliği başarılı email'i gönder
            var message = new Message(new[] { user.Email! },
                "Your Password Has Been Changed", htmlBody, null);
            
            await _emailSender.SendEmailAsync(message);
            
            // 7) Güvenlik: tüm refresh token’ları iptal et
            await _refreshTokenRepository.RevokeAllUserTokensAsync(user.Id);
            await _refreshTokenRepository.SaveAsync();
            
            // 8) Başarılı yanıt döndür
            return Ok(new
            {
                StatusCode = 200,
                Message = "Password changed successfully"
            });
        }

        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string email, [FromQuery] string token)
        {
            // 1) Email null veya boş gönderilmişse
            if (string.IsNullOrWhiteSpace(email))
            {
                return BadRequest(new ErrorDetails
                {
                    StatusCode = 400,
                    Message = "Email cannot be empty."
                });
            }

            // 2) Email'e sahip kullanıcı yoksa
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return BadRequest(new ErrorDetails
                {
                    StatusCode = 400,
                    Message = "Invalid Email Confirmation Request!" 
                });

            // 3) Token decode
            string decodedToken;
            try
            {
                var tokenBytes = WebEncoders.Base64UrlDecode(token);
                decodedToken = Encoding.UTF8.GetString(tokenBytes);
            }
            catch
            {
                return BadRequest(new ErrorDetails
                {
                    StatusCode = 400,
                    Message = "Invalid Token Format!!!" 
                });
            }

            // ✔ 4) Email zaten doğrulanmışsa
            if (user.EmailConfirmed)
            {
                return Conflict(new ErrorDetails
                {
                    StatusCode = 409,
                    Message = $"Provided Email '{email}' already confirmed ✔"
                });
            }

            // 5) Email doğrulama
            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);
            if (!result.Succeeded)
                return BadRequest(new ErrorDetails  
                {
                    StatusCode = 400,
                    Message = "Invalid Email Confirmation Request" 
                });
            
            // 6) Template parametreleri
            var parameters = new Dictionary<string, string>
            {
                { "UserName", user.UserName ?? user.Email! }
            };
            
            // 7) HTML body oluştur
            var htmlBody = await _emailTemplateService
                .RenderTemplateAsync("EmailConfirmedWelcome.html", parameters);

            // 8) Kullanıcıya hoş geldin email'i gönder
            var message = new Message(new[] { user.Email! },
                "Welcome! Your Email Has Been Confirmed", htmlBody, null);
            
            await _emailSender.SendEmailAsync(message);
            
            // 9) Email Başarılı olarak doğrulandı ✔.
            return Ok(new
            {
                StatusCode = 200,
                Message = "Email successfully confirmed ✔"
            });
        }

        [UnprocessableEntityFilter]
        [HttpPost("Verify2FA")]
        public async Task<IActionResult> Verify2Factor([FromBody] TwoFactorAuthDto twoFactorAuthDto)
        {
            // 1) Email adresine göre kullanıcıyı bul
            var user = await _userManager.FindByEmailAsync(twoFactorAuthDto.Email!);
            if (user is null)
                return Unauthorized(new AuthResponseDto{ ErrorMessage = "Invalid Authentication" });

            // 2) 2FA kodunu doğrula
            var is2FATokenValid = await _userManager
                .VerifyTwoFactorTokenAsync(user, "Email", twoFactorAuthDto.Token!); 

            if (!is2FATokenValid)
                return Unauthorized(new AuthResponseDto{ ErrorMessage = "Invalid 2FA code." });

            // 3) Başarısız giriş denemesi sayısını sıfırla
            await _userManager.ResetAccessFailedCountAsync(user);

            // 4) Kullanıcının rollerini al
            var roles = await _userManager.GetRolesAsync(user);

            // 5) JWT (JSON Web Token) oluştur
            var token = _jwtHandler.CreateToken(user, roles);

            // 6) Önceki refresh token'ları iptal et
            await _refreshTokenRepository.RevokeAllUserTokensAsync(user.Id); 

            // 7) Refresh Token oluştur
            var refreshToken = _jwtHandler.GenerateRefreshToken(user.Id);
            await _refreshTokenRepository.CreateAsync(refreshToken);
            await _refreshTokenRepository.SaveAsync();

            // 8) Başarılı kimlik doğrulama ve token'ı döndür
            return Ok(new AuthResponseDto 
            { 
                IsAuthSuccesful = true, 
                Token = token, 
                RefreshToken = refreshToken.Token 
            });
        }
        
        [UnprocessableEntityFilter]
        [HttpPost("RefreshToken")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto dto)
        {
            // 1) Access Token'dan userId al
            ClaimsPrincipal principal;
            try
            {
                principal = _jwtHandler.GetPrincipalFromExpiredToken(dto.AccessToken);
            }
            catch
            {
                return BadRequest(new ErrorDetails
                {
                    StatusCode = 400,
                    Message = "Invalid access token"
                });
            }

            var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return BadRequest(new ErrorDetails
                {
                    StatusCode = 400,
                    Message = "Invalid token claims"
                });

            // 2) Refresh Token DB kontrolü
            var storedRefreshToken = await _refreshTokenRepository.GetByTokenAsync(dto.RefreshToken);
            if (storedRefreshToken == null)
                return Unauthorized(new ErrorDetails 
                { 
                    StatusCode = 401, 
                    Message = "Invalid refresh token" 
                });

            // 3) Token user ilişkisi kontrolü
            if (storedRefreshToken.UserId != userId)
                return Unauthorized(new ErrorDetails 
                { 
                    StatusCode = 401, 
                    Message = "Refresh token mismatch!" 
                });

            // 4) Expiry kontrol
            if (storedRefreshToken.ExpiryDate < DateTime.UtcNow)
                return Unauthorized(new ErrorDetails 
                { 
                    StatusCode = 401, 
                    Message = "Refresh token expired" 
                });
            
            // 5) Revoked kontrol
            if (storedRefreshToken.IsRevoked)
                return Unauthorized(new ErrorDetails 
                { 
                    StatusCode = 401, 
                    Message = "Refresh token revoked" 
                });

            // 6) Kullanıcıyı DB’den getir
            var user = await _userManager.FindByIdAsync(userId);
            var roles = await _userManager.GetRolesAsync(user);

            // 7) Yeni Access Token üret
            var newAccessToken = _jwtHandler.CreateToken(user, roles);

            // 8) Yeni Refresh Token üret
            var newRefreshToken = _jwtHandler.GenerateRefreshToken(userId);

            // 9) Eski Token revoke edilsin
            storedRefreshToken.IsRevoked = true;
            storedRefreshToken.RevokedDate = DateTime.Now;

            // 10) Yeni Refresh Token kaydedilsin
            await _refreshTokenRepository.CreateAsync(newRefreshToken);
            await _refreshTokenRepository.SaveAsync();

            return Ok(new RefreshTokenRequestDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken.Token
            });
        }

        [Authorize(Roles = "Admin, Manager, User")]
        [SkipJsonValidation]
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            // 1) Kullanıcı bilgilerini Access token'dan al
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // 2) Tüm refresh token'ları iptal et
            await _refreshTokenRepository.RevokeAllUserTokensAsync(userId!);
            await _refreshTokenRepository.SaveAsync();

            return NoContent();
        }

        [Authorize(Roles = "Admin, Manager, User")]
        [SkipJsonValidation]
        [HttpPost("Enable2FA/Request")]
        public async Task<IActionResult> RequestEnable2FA()
        {
            // 1) Kullanıcı bilgilerini Access token'dan al
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);
            
            // 2) Kullanıcı bulunamazsa Unauthorized döndür
            if (user is null)
                return Unauthorized();
            
            // 3) Email doğrulanmamışsa hata döndür
            if (!user.EmailConfirmed)
                return BadRequest(new ErrorDetails
                {
                    StatusCode = 400,
                    Message = "Email must be confirmed before enabling 2FA."
                });
            
            // 4) 2FA zaten etkinse hata döndür
            if (user.TwoFactorEnabled)
                return BadRequest(new ErrorDetails
                {
                    StatusCode = 400,
                    Message = "Two-factor authentication is already enabled."
                });

            // 5) 2FA kodunu oluştur ve email olarak gönder
            var token = await _userManager.GenerateTwoFactorTokenAsync(user, "Email");

            // 6) Template parametreleri
            var parameters = new Dictionary<string, string>
            {
                { "UserName", user.UserName ?? user.Email! },
                { "Code", token },
                { "ExpireMinute", "5" } // şimdilik sabit
            };
            
            // 7) HTML body oluştur
            var htmlBody = await _emailTemplateService
                .RenderTemplateAsync("EnableTwoFactorVerification.html", parameters);
            
            // 8) Kullanıcıya 2FA doğrulama kodunu email gönder
            var message = new Message(new[] { user.Email! },
                "Enable Two-Factor Authentication", htmlBody, null);

            await _emailSender.SendEmailAsync(message);
            
            // 9) Başarılı yanıt döndür
            return Ok(new
            {
                StatusCode = 200,
                Message = "2FA verification code has been sent to your email."
            });
        }

        [Authorize(Roles = "Admin, Manager, User")]
        [UnprocessableEntityFilter]
        [HttpPost("Enable2FA/Confirm")]
        public async Task<IActionResult> Enable2FA([FromBody] EnableTwoFactorAuthDto dto)
        {
            // 1) Kullanıcı bilgilerini Access token'dan al
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);

            // 2) Kullanıcı bulunamazsa Unauthorized döndür
            if (user is null)
                return Unauthorized();
            
            // 3) Email doğrulanmamışsa hata döndür
            if (!user.EmailConfirmed)
            {
                return BadRequest(new ErrorDetails
                {
                    StatusCode = 400,
                    Message = "Email must be confirmed before enabling 2FA."
                });
            }
            
            // 4) 2FA zaten etkinse hata döndür
            if (user.TwoFactorEnabled)
            {
                return BadRequest(new ErrorDetails
                {
                    StatusCode = 400,
                    Message = "Two-factor authentication is already enabled."
                });
            }

            // 5) Kullanıcıdan gönderilen kodu doğrula
            var isValid = await _userManager.VerifyTwoFactorTokenAsync(user, "Email", dto.Code);
            if (!isValid)
            {
                return Unauthorized(new ErrorDetails
                {
                    StatusCode = 401,
                    Message = "Invalid 2FA code."
                });
            }

            // 6) 2FA'yı etkinleştir
            await _userManager.SetTwoFactorEnabledAsync(user, true);

            // 7) Template parametreleri
            var parameters = new Dictionary<string, string>
            {
                { "UserName", user.UserName ?? user.Email! }
            };
            
            // 8) HTML body oluştur
            var htmlBody = await _emailTemplateService
                .RenderTemplateAsync("TwoFactorEnabled.html", parameters);
            
            // 9) Kullanıcıya 2FA etkinleştirildiğine dair email gönder
            var message = new Message(new[] { user.Email! },
                "Two-Factor Authentication Enabled", htmlBody, null);
            
            await _emailSender.SendEmailAsync(message);
            
            // 10) Güvenlik: tüm refresh token’ları iptal et
            await _refreshTokenRepository.RevokeAllUserTokensAsync(user.Id);
            await _refreshTokenRepository.SaveAsync();

            // 11) Başarılı yanıt döndür
            return Ok(new
            {
                StatusCode = 200,
                Message = "Two-factor authentication has been enabled."
            });
        }

        [Authorize(Roles = "Admin, Manager, User")]
        [SkipJsonValidation]
        [HttpPost("Disable2FA")]
        public async Task<IActionResult> Disable2FA()
        {
            // 1) Kullanıcı bilgilerini Access token'dan al
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);

            // 2) Kullanıcı bulunamazsa Unauthorized döndür
            if (user is null)
                return Unauthorized();
            
            // 3) 2FA zaten devre dışıysa hata döndür
            if (!user.TwoFactorEnabled)
            {
                return BadRequest(new ErrorDetails
                {
                    StatusCode = 400,
                    Message = "Two-factor authentication is not enabled."
                });
            }
            
            // 4) 2FA'yı devre dışı bırak
            await _userManager.SetTwoFactorEnabledAsync(user, false);

            // 5) Güvenlik: tüm refresh token’ları iptal et
            await _refreshTokenRepository.RevokeAllUserTokensAsync(user.Id);
            await _refreshTokenRepository.SaveAsync();

            // 6) Template parametreleri
            var parameters = new Dictionary<string, string>
            {
                { "UserName", user.UserName ?? user.Email! }
            };
            
            // 7) HTML body oluştur
            var htmlBody = await _emailTemplateService
                .RenderTemplateAsync("TwoFactorDisabled.html", parameters);
            
            // 8) Kullanıcıya 2FA devre dışı bırakıldığına dair email gönder
            var message = new Message(new[] { user.Email! }, 
                "Two-Factor Authentication Disabled", htmlBody, null);

            await _emailSender.SendEmailAsync(message);

            // 9) Başarılı yanıt döndür
            return Ok(new
            {
                StatusCode = 200,
                Message = "Two-factor authentication has been disabled."
            });
        }

        private async Task<IActionResult> GenerateOTPFor2Factor(AppUser user)
        {
            // 1) Email ile 2FA token'ı oluştur. 
            var token = await _userManager.GenerateTwoFactorTokenAsync(user, "Email");

             // 2) Template parametreleri
            var parameters = new Dictionary<string, string>
            {
                { "UserName", user.UserName ?? user.Email! },
                { "Code", token },
                { "ExpireMinute", "5" }
            };
            
            // 3) HTML body oluştur
            var htmlBody = await _emailTemplateService
                .RenderTemplateAsync("TwoFactorCode.html", parameters);

            // 4) 2FA Kodunu Email gönder
            var message = new Message(new[] { user.Email! }, "Your 2FA Code", htmlBody, null);
            
            await _emailSender.SendEmailAsync(message);

            // 5) Başarılı yanıt döndür
            return Ok(new
            {
                StatusCode = 200,
                Message = "2FA code has been sent to your email."
            });
        }   
    }
}