
namespace Entities.DataTransferObjects 
{ 
    public record UserForAuthenticationDto
    {
        public string? Email { get; init; }
        public string? Password { get; init; }
    }
}

