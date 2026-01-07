using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Repositories.Abstract;
using Services.Abstract;

namespace Services.Concrete
{
    public class BackgroundJobService : IBackgroundJobService
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly UserManager<AppUser> _userManager;
        
        public BackgroundJobService (IRefreshTokenRepository refreshTokenRepository, UserManager<AppUser> userManager)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _userManager = userManager;
        }

        public async Task CleanExpiredTokensAsync()
        {
            await _refreshTokenRepository.DeleteExpiredTokensAsync();
            Console.WriteLine($"[Hangfire] Temizlik yapıldı: {DateTime.Now}");
        }

        public async Task DeleteUnconfirmedUsersAsync()
        {
            var thresholdDate = DateTime.Now.AddDays(-1);
            
            var deletedCount = await _userManager.Users
                .Where(u => !u.EmailConfirmed && u.RegisterDate < thresholdDate)
                .ExecuteDeleteAsync();

            if (deletedCount >= 0)
            {
                Console.WriteLine($"[Hangfire] {deletedCount} adet doğrulanmamış çöp kullanıcı silindi.");
            }
        }
    }
}
