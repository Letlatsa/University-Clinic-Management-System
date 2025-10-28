using System.ComponentModel.DataAnnotations;

namespace University_Clinic_Management_System.Models
{
    public class Appointments
    {
        [Key]
        public int appointmentId { get; set; }

        [Required, StringLength(255)] 
        public string PatientName { get; set; } 

        [Required]
        public int DoctorId { get; set; }
        public Doctors? Doctor { get; set; }

        [Required(ErrorMessage = "Appointment Date is required.")]
        public DateOnly AppointmentDate { get; set; }

        [Required(ErrorMessage = "Appointment Time is required.")]
        public TimeOnly appointmentTime { get; set; }

        [Required, StringLength(100)]
        public string Status { get; set; }

        public Appointments()
        {
            Status = "pending";
        }
    }
}