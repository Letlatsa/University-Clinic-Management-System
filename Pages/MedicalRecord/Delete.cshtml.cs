using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using University_Clinic_Management_System.Data;
using University_Clinic_Management_System.Models;

namespace University_Clinic_Management_System.Pages.MedicalRecord
{
    public class DeleteModel : PageModel
    {
        private readonly University_Clinic_Management_System.Data.ApplicationDbContext _context;

        public DeleteModel(University_Clinic_Management_System.Data.ApplicationDbContext context)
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

            var medicalrecords = await _context.MedicalRecords.FirstOrDefaultAsync(m => m.RecordId == id);

            if (medicalrecords == null)
            {
                return NotFound();
            }
            else
            {
                MedicalRecords = medicalrecords;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalrecords = await _context.MedicalRecords.FindAsync(id);
            if (medicalrecords != null)
            {
                MedicalRecords = medicalrecords;
                _context.MedicalRecords.Remove(MedicalRecords);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
