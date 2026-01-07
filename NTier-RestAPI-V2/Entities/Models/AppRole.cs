using Microsoft.AspNetCore.Identity;

namespace Entities.Models
{ 
    public class AppRole : IdentityRole
    {
        public string? Description { get; set; }
    }
}
