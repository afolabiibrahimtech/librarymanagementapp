using librarymanagementapp.Models;
using Microsoft.AspNetCore.Identity;

namespace librarymanagementapp.Data
{
    public class SeedData
    {
        public static async Task Initialize(IServiceProvider services)
        {
            RoleManager<IdentityRole> roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            UserManager<ApplicationUser> userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "Staff" };

            foreach (string role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            string adminEmail = "admin@library.com";
            ApplicationUser? admin = await userManager.FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new ApplicationUser();
                admin.UserName = adminEmail;
                admin.Email = adminEmail;
                admin.FullName = "Library Admin";
                await userManager.CreateAsync(admin, "Admin123!");
            }

            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}