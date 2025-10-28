using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace University_Clinic_Management_System.Models
{
    public class MedicalRecords
    {
        [Key]
        public int RecordId { get; set; }

        [Required, ForeignKey("Patient")]
        public int PatientId { get; set; }
        public Patients Patient { get; set; } // Navigation property

        [Required]
        public string NurseName { get; set; }
       
        [Required, StringLength(255)]
        public string Diagnosis { get; set; }

        [StringLength(1000)]
        public string TreatmentPlan { get; set; }

        [Required]
        public DateTime RecordDate { get; set; }

        public DateTime? LastUpdatedDate { get; set; }

        [Required]
        public RecordStatus Status { get; set; } // Active, Inactive, Archived
           
    }

    public enum RecordStatus
    {
        Active,
        Inactive,
        Archived
    }
}