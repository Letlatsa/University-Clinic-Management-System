    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization; // Add this using statement
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.EntityFrameworkCore;
    using University_Clinic_Management_System.Data;
    using University_Clinic_Management_System.Models;

    namespace University_Clinic_Management_System.Pages.Appointment
    {
        [Authorize(Policy = "CanViewAppointment")] // Add this attribute to enforce the policy
        public class IndexModel : PageModel
        {
            private readonly University_Clinic_Management_System.Data.ApplicationDbContext _context;

            public IndexModel(University_Clinic_Management_System.Data.ApplicationDbContext context)
            {
                _context = context;
            }

            public IList<Appointments> Appointments { get; set; } = default!;

            public async Task OnGetAsync()
            {
                Appointments = await _context.Appointments
                    .Include(a => a.Doctor)
                    .ToListAsync();
            }
        }
    }