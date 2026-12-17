using Microsoft.AspNetCore.Identity;
using GymSystem.Models;
namespace GymSystem.DataSeeding
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

    }
}