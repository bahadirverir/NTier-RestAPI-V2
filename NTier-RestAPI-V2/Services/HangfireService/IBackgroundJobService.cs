
namespace Services.Abstract
{ 
    public interface IBackgroundJobService
    {
        Task CleanExpiredTokensAsync();
        Task DeleteUnconfirmedUsersAsync();
    }
}
