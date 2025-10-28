using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using University_Clinic_Management_System.Data;
using University_Clinic_Management_System.Models;

namespace University_Clinic_Management_System.Pages.Appointment
{
    [Authorize(Roles = "Admin, Nurse,Doctor")] 
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Appointments Appointments { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Appointments = await _context.Appointments
                .Include(a => a.Doctor).FirstOrDefaultAsync(m => m.appointmentId == id);

            if (Appointments == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Appointments = await _context.Appointments.FindAsync(id);

            if (Appointments != null)
            {
                _context.Appointments.Remove(Appointments);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}