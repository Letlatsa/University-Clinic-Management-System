using System.ComponentModel.DataAnnotations;

namespace University_Clinic_Management_System.Models
{
    public class Doctors
    {
        [Key]
        public int DoctorId { get; set; }
        
        [Required(ErrorMessage = "Name is required."), StringLength(50)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Specialization is required."), StringLength(100)]
        public string Specialization { get; set; }

        [Required(ErrorMessage = "Contact is required."), StringLength(12)]
        public string ContactInfo { get; set; }
        
    }
}
