using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Repositories;
using WebApi.TokenProviders;

namespace WebApi.ServiceExtensions 
{ 
    public static class IdentityServiceExtension
    {
        public static void ConfigureIdentity(this IServiceCollection services)
        {
            var builder = services.AddIdentity<AppUser, AppRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequiredUniqueChars = 3;
                options.Password.RequireNonAlphanumeric = true;
                
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = true;
                
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);

                options.Tokens.EmailConfirmationTokenProvider = "email-confirmation";
                options.Tokens.PasswordResetTokenProvider = "password-reset";
            })
                .AddTokenProvider<EmailConfirmationTokenProvider<AppUser>>("email-confirmation")
                .AddTokenProvider<PasswordResetTokenProvider<AppUser>>("password-reset")
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();
            
            services.Configure<EmailConfirmationTokenProviderOptions>(options =>
            {
                options.TokenLifespan = TimeSpan.FromHours(24); // Email confirmation tokens valid for 24 hours
            });

            services.Configure<PasswordResetTokenProviderOptions>(options =>
            {
                options.TokenLifespan = TimeSpan.FromMinutes(15); // Password reset tokens valid for 15 minutes
            });
        }
    }
}