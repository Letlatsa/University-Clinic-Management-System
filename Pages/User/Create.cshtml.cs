using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using University_Clinic_Management_System.Models;

namespace University_Clinic_Management_System.Pages.User
{
    //[Authorize("Admin")]
    public class CreateModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager; // Inject RoleManager

        public CreateModel(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager; // Initialize RoleManager
        }

        [BindProperty]
        public ApplicationUser ApplicationUser { get; set; }

        [BindProperty]
        public string Password { get; set; }

        [BindProperty]
        public string SelectedRole { get; set; } // Property to hold the selected role

        public SelectList RoleOptions { get; set; }

        public IActionResult OnGet()
        {
            RoleOptions = new SelectList(new[] { "Admin", "Doctor", "Nurse", "Assistant", "Staff", "Student" });
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                RoleOptions = new SelectList(new[] { "Admin", "Doctor", "Nurse", "Assistant", "Staff", "Student" });
                return Page();
            }

            var user = new ApplicationUser
            {
                UserName = ApplicationUser.UserName,
                Email = ApplicationUser.Email,
                Name = ApplicationUser.Name,
                ContactInfo = ApplicationUser.ContactInfo,
                Role = SelectedRole // Assign the selected role to the ApplicationUser.Role property
            };

            var result = await _userManager.CreateAsync(user, Password);

            if (result.Succeeded)
            {
                // Assign the selected role to the new user using UserManager
                if (!string.IsNullOrEmpty(SelectedRole))
                {
                    var roleResult = await _userManager.AddToRoleAsync(user, SelectedRole);
                    if (roleResult.Succeeded)
                    {
                        return RedirectToPage("./Index");
                    }
                    else
                    {
                        foreach (var error in roleResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, $"Error assigning role '{SelectedRole}': {error.Description}");
                        }
                        await _userManager.DeleteAsync(user); // Clean up if role assignment fails
                        RoleOptions = new SelectList(new[] { "Admin", "Doctor", "Nurse", "Assistant", "Staff", "Student" });
                        return Page();
                    }
                }

                return RedirectToPage("./Index"); // Redirect even if no role is selected (you might want to enforce role selection)
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            RoleOptions = new SelectList(new[] { "Admin", "Doctor", "Nurse", "Assistant", "Staff", "Student" });
            return Page();
        }
    }
}