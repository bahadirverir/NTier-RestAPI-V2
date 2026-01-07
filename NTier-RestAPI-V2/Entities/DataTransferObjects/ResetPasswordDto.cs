
namespace Entities.DataTransferObjects
{ 
    public class ResetPasswordDto
    {
        public string? Password { get; set; }
        public string? Email { get; set; }
        public string? Token { get; set; }
    }
}
