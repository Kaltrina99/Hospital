using Hospital.Modals;
using Hospital.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Hospital.Utilities
{
    public class DbInitializer : IDbInitializer
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public DbInitializer(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context,
            IConfiguration configuration)
        {
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _roleManager = roleManager ?? throw new ArgumentNullException(nameof(roleManager));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public void Initialize()
        {
            if (_context.Database.GetPendingMigrations().Any())
            {
                _context.Database.Migrate();
            }

            var roles = new[]
            {
                WebSiteRoles.WebSite_Admin,
                WebSiteRoles.WebSite_Patient,
                WebSiteRoles.WebSite_Doctor
            };

            foreach (var role in roles)
            {
                if (!_roleManager.RoleExistsAsync(role).GetAwaiter().GetResult())
                {
                    var roleResult = _roleManager.CreateAsync(new IdentityRole(role)).GetAwaiter().GetResult();
                    if (!roleResult.Succeeded)
                    {
                        throw new ApplicationException(
                            $"Role creation failed for '{role}': {string.Join(", ", roleResult.Errors.Select(error => error.Description))}");
                    }
                }
            }

            SeedAdminIfConfigured();
        }

        private void SeedAdminIfConfigured()
        {
            var email = _configuration["InitialAdmin:Email"];
            var password = _configuration["InitialAdmin:Password"];

            if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Both InitialAdmin:Email and InitialAdmin:Password must be configured to seed an administrator.");
            }

            var adminUser = _userManager.FindByEmailAsync(email).GetAwaiter().GetResult();
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = email,
                    Email = email
                };

                var createResult = _userManager.CreateAsync(adminUser, password).GetAwaiter().GetResult();
                if (!createResult.Succeeded)
                {
                    throw new ApplicationException(
                        $"Administrator creation failed: {string.Join(", ", createResult.Errors.Select(error => error.Description))}");
                }
            }

            if (!_userManager.IsInRoleAsync(adminUser, WebSiteRoles.WebSite_Admin).GetAwaiter().GetResult())
            {
                var roleResult = _userManager.AddToRoleAsync(adminUser, WebSiteRoles.WebSite_Admin).GetAwaiter().GetResult();
                if (!roleResult.Succeeded)
                {
                    throw new ApplicationException(
                        $"Administrator role assignment failed: {string.Join(", ", roleResult.Errors.Select(error => error.Description))}");
                }
            }
        }
    }
}
