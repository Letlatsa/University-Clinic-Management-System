using Microsoft.AspNetCore.Identity;

namespace University_Clinic_Management_System.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Role { get; set; }
        public string Name { get; set; }
        public string ContactInfo { get; set; }
    }
}