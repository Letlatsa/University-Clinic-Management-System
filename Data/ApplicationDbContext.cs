using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using University_Clinic_Management_System.Models;

namespace University_Clinic_Management_System.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser> 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Doctors> Doctors { get; set; }
        public DbSet<Appointments> Appointments { get; set; }
        public DbSet<Patients> Patients { get; set; }
        //public DbSet<Users> Users { get; set; }
        public DbSet<MedicalRecords> MedicalRecords { get; set; }

    }
}