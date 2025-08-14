using Microsoft.AspNetCore.Identity;
using System.Data;

namespace Quran.Models.Entities
{
    public class MyUser : IdentityUser
    {
        public bool IsLoggedIn { get; set; }
        public Role Role { get; set; } = Role.User; 
    }
}
