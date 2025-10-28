using System.ComponentModel.DataAnnotations;

namespace University_Clinic_Management_System.Models
{
    public class Patients
    {
        [Key]
        public int PatientId { get; set; }

        [Required(ErrorMessage = "Name is required."), StringLength(50)]
        public string Name { get; set; }

        [Required]
        public DateOnly DateOfBirth { get; set; }

        [Required, StringLength(12)]
        public string ContactInfo { get; set; }

        [Required, StringLength(50)]
        public string Address { get; set; }

    }
}
