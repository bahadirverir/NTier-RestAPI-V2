
namespace Entities.DataTransferObjects
{ 
    public class TwoFactorAuthDto
    {
        public string? Email { get; set; }
        public string? Token { get; set; }
    }
}
