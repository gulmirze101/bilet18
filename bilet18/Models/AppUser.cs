using Microsoft.AspNetCore.Identity;

namespace bilet18.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}
