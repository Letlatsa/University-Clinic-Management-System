using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using University_Clinic_Management_System.Data;
using University_Clinic_Management_System.Models;

namespace University_Clinic_Management_System.Pages.MedicalRecord
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["PatientId"] = new SelectList(_context.Patients, "PatientId", "Name");
            ViewData["StatusOptions"] = new SelectList(new[] { "Active", "Inactive", "Archived" });
            return Page();
        }

        [BindProperty]
        public MedicalRecords MedicalRecords { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                ViewData["PatientId"] = new SelectList(_context.Patients, "PatientId", "Name");
                ViewData["StatusOptions"] = new SelectList(new[] { "Active", "Inactive", "Archived" });
                return Page(); // Return the page to display validation errors
            }

            try
            {
                _context.MedicalRecords.Add(MedicalRecords);
                await _context.SaveChangesAsync();

                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                //log the error
                ViewData["PatientId"] = new SelectList(_context.Patients, "PatientId", "Name");
                ViewData["StatusOptions"] = new SelectList(new[] { "Active", "Inactive", "Archived" });
                ModelState.AddModelError(string.Empty, "An error occurred while saving the record.");
                return Page();
            }
        }
        public JsonResult OnGetSearchPatients(string searchText)
        {
            var patients = _context.Patients
                .Where(p => p.Name.Contains(searchText))
                .Select(p => new { value = p.PatientId, text = p.Name })
                .ToList();

            return new JsonResult(patients);
        }
    }
}