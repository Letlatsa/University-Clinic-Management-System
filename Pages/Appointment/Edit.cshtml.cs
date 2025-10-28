using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using University_Clinic_Management_System.Data;
using University_Clinic_Management_System.Models;
using System;

namespace University_Clinic_Management_System.Pages.Appointment
{
    [Authorize(Roles = "Admin, Nurse, Staff, Doctor")]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Appointments Appointments { get; set; }

        public SelectList DoctorList { get; set; }
        public SelectList StatusList { get; set; }

        public async Task<IActionResult>
    OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Appointments = await _context.Appointments
            .Include(a => a.Doctor) // Assuming there's a Doctor navigation property
            .FirstOrDefaultAsync(a => a.appointmentId == id);

            if (Appointments == null)
                return NotFound();

            // Populate DoctorList for the dropdown
            DoctorList = new SelectList(await _context.Doctors.ToListAsync(), "DoctorId", "Name");

            // Populate StatusList for the dropdown
            StatusList = new SelectList(new List<string>
        { "Scheduled", "Completed", "Cancelled" });

            return Page();
        }

        public async Task<IActionResult>
            OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Repopulate dropdown lists on validation failure
                DoctorList = new SelectList(await _context.Doctors.ToListAsync(), "DoctorId", "Name");
                StatusList = new SelectList(new List<string>
                { "Scheduled", "Completed", "Cancelled" });
                return Page();
            }

            _context.Attach(Appointments).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Appointments.Any(a => a.appointmentId == Appointments.appointmentId))
                    return NotFound();
                else
                    throw;
            }

            return RedirectToPage("./Index");
        }
    }
}
