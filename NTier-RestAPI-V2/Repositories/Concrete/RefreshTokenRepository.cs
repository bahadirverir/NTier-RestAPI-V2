using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Repositories.Abstract;

namespace Repositories.Concrete
{ 
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly InfrastructureDbContext _context;

        public RefreshTokenRepository(InfrastructureDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(RefreshToken token)
        {
            await _context.RefreshTokens.AddAsync(token);
        }

        public async Task<RefreshToken?> GetByTokenAsync(string token)
        {
            return await _context.RefreshTokens
                .FirstOrDefaultAsync(r => r.Token == token && !r.IsRevoked);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task RevokeAllUserTokensAsync(string userId)
        {
            await _context.RefreshTokens
                .Where(r => r.UserId == userId && !r.IsRevoked) 
                .ExecuteUpdateAsync(s => s
                    .SetProperty(t => t.IsRevoked, true)
                    .SetProperty(t => t.RevokedDate, DateTime.Now));
        }

        public async Task DeleteExpiredTokensAsync()
        {
            await _context.RefreshTokens
                .Where(r => r.ExpiryDate < DateTime.Now || r.IsRevoked)
                .ExecuteDeleteAsync(); 
        }
    }
}