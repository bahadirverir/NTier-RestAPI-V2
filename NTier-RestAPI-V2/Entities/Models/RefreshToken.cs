
namespace Entities.Models
{ 
    public class RefreshToken
    {
        public Guid Id { get; set; }
        public string Token { get; set; }
        public string UserId { get; set; }
        public DateTime ExpiryDate { get; set; }
        public AppUser User { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime RevokedDate { get; set; }
    }
}