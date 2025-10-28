using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using University_Clinic_Management_System.Data;
using University_Clinic_Management_System.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Use ApplicationUser instead of IdentityUser
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyConnection")));

// Add session services.
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanEditAndDeleteAppointment", policy =>
        policy.RequireRole("Admin", "Nurse", "Doctor")); // Only Admin and Nurse can edit/delete

    options.AddPolicy("CanViewAppointment", policy =>
        policy.RequireRole("Admin", "Nurse", "Doctor", "Assistant", "Staff", "Student")); // All these roles can view

    options.AddPolicy("CanCreateAppointment", policy =>
        policy.RequireRole("Admin", "Nurse", "Doctor", "Assistant", "Staff", "Student")); // Admin, Nurse, Assistant, and Students can create

    // New policies for finer-grained control
    options.AddPolicy("CanEditAppointment", policy =>
        policy.RequireRole("Admin", "Nurse", "Doctor"));

    options.AddPolicy("CanDeleteAppointment", policy =>
        policy.RequireRole("Admin", "Nurse", "Doctor"));

    options.AddPolicy("CanViewMedicalRecords", policy =>
    policy.RequireRole("Admin", "Doctor", "Nurse", "Staff", "Student"));

    options.AddPolicy("CanEditMedicalRecords", policy =>
        policy.RequireRole("Admin", "Doctor", "Nurse"));

    options.AddPolicy("CanDeleteMedicalRecords", policy =>
        policy.RequireRole("Admin", "Doctor"));
});

// Configure Razor Pages
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizePage("/Appointment/Index", "CanViewAppointment");
    options.Conventions.AuthorizePage("/Appointment/Create", "CanCreateAppointment");        
    options.Conventions.AuthorizePage("/Appointment/Edit", "CanEditAppointment");         
    options.Conventions.AuthorizePage("/Appointment/Delete", "CanDeleteAppointment");
    options.Conventions.AuthorizePage("/MedicalRecord/Index", "CanViewMedicalRecords");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Add the authentication middleware here
app.UseAuthentication();
app.UseAuthorization();

app.UseSession(); // Add session middleware.

app.MapRazorPages();

// Create roles
using (var scope = app.Services.CreateScope())
{
    var serviceProvider = scope.ServiceProvider;
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

    string[] roles = { "Admin", "Doctor", "Nurse", "Assistant", "Staff", "Student" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var result = await roleManager.CreateAsync(new IdentityRole(role));
            if (result.Succeeded)
            {
                logger.LogInformation($"Role '{role}' created successfully.");
            }
            else
            {
                logger.LogError($"Error creating role '{role}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
    }
}

app.Run();