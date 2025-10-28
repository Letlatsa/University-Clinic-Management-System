using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using University_Clinic_Management_System.Data;
using University_Clinic_Management_System.Models;
using Microsoft.AspNetCore.Identity;

namespace University_Clinic_Management_System.Pages.MedicalRecord
{
    [Authorize(Roles = "Admin,Doctor,Nurse,Staff,Student")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public int PageIndex { get; set; } = 1;
        public int TotalPages { get; set; }
        public string CurrentFilter { get; set; }

        public IndexModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IList<MedicalRecords> MedicalRecords { get; set; }

        public bool HasRecords { get; set; }
        public bool IsRestrictedUser { get; set; }

        public async Task OnGetAsync(string search, int pageIndex = 1)
        {
            PageIndex = pageIndex;
            CurrentFilter = search;

            var user = await _userManager.GetUserAsync(User);
            IsRestrictedUser = User.IsInRole("Staff") || User.IsInRole("Student");

            var query = _context.MedicalRecords
                .Include(m => m.Patient)
                .AsQueryable();

            if (IsRestrictedUser)
            {
                query = query.Where(m => m.Patient.Name == user.Name);
            }

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(m =>
                    m.Patient.Name.Contains(search) ||
                    m.Diagnosis.Contains(search) ||
                    m.TreatmentPlan.Contains(search));
            }

            var pageSize = 10; // Adjust as needed
            var count = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            MedicalRecords = await query
                .OrderByDescending(m => m.RecordDate)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            HasRecords = MedicalRecords.Any();
        }
    }
}