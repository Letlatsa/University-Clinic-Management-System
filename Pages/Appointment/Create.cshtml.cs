using Microsoft.AspNetCore.Authorization; // Add this using statement
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using University_Clinic_Management_System.Data;
using University_Clinic_Management_System.Models;

namespace University_Clinic_Management_System.Pages.Appointment
{
    [Authorize(Policy = "CanCreateAppointment")] // This attribute is crucial
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Appointments Appointments { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            ViewData["DoctorId"] = new SelectList(await _context.Doctors.ToListAsync(), "DoctorId", "Name");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["DoctorId"] = new SelectList(await _context.Doctors.ToListAsync(), "DoctorId", "Name");
                return Page();
            }

            // Status is set to "pending" by default in the Appointments model constructor
            _context.Appointments.Add(Appointments);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}