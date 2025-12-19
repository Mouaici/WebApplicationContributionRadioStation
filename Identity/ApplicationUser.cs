using Microsoft.AspNetCore.Identity;
using WebApplication4.Models;

namespace WebApplication4.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public int? ContributorId { get; set; }
        public Contributor? Contributor { get; set; }
    }
}
