using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using University_Clinic_Management_System.Data;
using University_Clinic_Management_System.Models;

namespace University_Clinic_Management_System.Pages.MedicalRecord
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public MedicalRecords MedicalRecords { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalRecords = await _context.MedicalRecords.FirstOrDefaultAsync(m => m.RecordId == id);
            if (medicalRecords == null)
            {
                return NotFound();
            }
            MedicalRecords = medicalRecords;
            ViewData["PatientId"] = new SelectList(_context.Patients, "PatientId", "Name");
            ViewData["StatusOptions"] = new SelectList(new[] { "Active", "Inactive", "Archived" });
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                ViewData["PatientId"] = new SelectList(_context.Patients, "PatientId", "Name");
                ViewData["StatusOptions"] = new SelectList(new[] { "Active", "Inactive", "Archived" });
                return Page();
            }

            _context.Attach(MedicalRecords).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MedicalRecordsExists(MedicalRecords.RecordId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool MedicalRecordsExists(int id)
        {
            return _context.MedicalRecords.Any(e => e.RecordId == id);
        }
    }
}