
namespace Entities.DataTransferObjects
{
    public class AuthResponseDto
    {
        public bool IsAuthSuccesful { get; set; }
        public string? ErrorMessage { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
    }
}