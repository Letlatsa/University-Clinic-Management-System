using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using University_Clinic_Management_System.Data;
using University_Clinic_Management_System.Models;
using System.Linq;
using System.Collections.Generic;
using System;

namespace University_Clinic_Management_System.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class ReportsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ReportsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public int TotalUsers { get; set; }
        public int TotalPatients { get; set; }
        public int TotalAppointments { get; set; }
        public Dictionary<string, int> AppointmentStatusCount { get; set; }
        public Dictionary<string, int> DailyAppointments { get; set; }
        public Dictionary<string, int> UserRoleCount { get; set; }

        public async Task OnGetAsync()
        {
            TotalUsers = await _context.Users.CountAsync();
            TotalPatients = await _context.Patients.CountAsync();
            TotalAppointments = await _context.Appointments.CountAsync();

            // Get appointment status counts
            AppointmentStatusCount = await _context.Appointments
                .GroupBy(a => a.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(g => g.Status, g => g.Count);

            // Get user role counts
            UserRoleCount = await _context.UserRoles
                .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, RoleName = r.Name })
                .GroupBy(x => x.RoleName)
                .Select(g => new { RoleName = g.Key, Count = g.Count() })
                .ToDictionaryAsync(g => g.RoleName, g => g.Count);

            // Get daily appointments - first get the raw data
            var thirtyDaysAgo = DateTime.Now.AddDays(-30);
            var appointments = await _context.Appointments
                .Where(a => a.AppointmentDate >= DateOnly.FromDateTime(thirtyDaysAgo))
                .Select(a => new { a.AppointmentDate })
                .ToListAsync();

            // Then process in memory
            DailyAppointments = appointments
                .GroupBy(a => a.AppointmentDate.ToString("yyyy-MM-dd"))
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}