using Entities.Models;

namespace Repositories.Abstract
{ 
    public interface IRefreshTokenRepository
    {
        Task CreateAsync(RefreshToken token);
        Task<RefreshToken?> GetByTokenAsync(string token);
        Task SaveAsync();
        Task RevokeAllUserTokensAsync(string userId);
        Task DeleteExpiredTokensAsync();
    }
}
