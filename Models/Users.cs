using System.ComponentModel.DataAnnotations;

namespace University_Clinic_Management_System.Models
{
    public class Users
    {
        [Key]
        public int UserId { get; set; }

        [Required, StringLength(50)]
        public string Username { get; set; }

        [Required, StringLength(50)]
        public string Password { get; set; }

        [Required, StringLength(50)]
        public string Role { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; }

        [Required, StringLength(12)]
        public string ContactInfo { get; set; }
    }
}
