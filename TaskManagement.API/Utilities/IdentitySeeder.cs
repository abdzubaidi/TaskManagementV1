using Microsoft.AspNetCore.Identity;
using System.Data;
using TaskManagement.API.Models.DTOs.Users;

namespace TaskManagement.API.Utilities
{
    public static class IdentitySeeder
    {

        public static async Task SeedUsersAndRolesAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            //since this is in-memory db, no need to check if roles already exists. 
            await roleManager.CreateAsync(new IdentityRole("Admin"));
            await roleManager.CreateAsync(new IdentityRole("User"));

            var admin = new IdentityUser
            {
                UserName = "admin@tasks.com",
                Email = "admin@tasks.com"
            };
            await userManager.CreateAsync(admin, "pass@123");
            await userManager.AddToRoleAsync(admin, "Admin");

            var user = new IdentityUser
            {
                UserName = "user@tasks.com",
                Email = "user@tasks.com"
            };
            await userManager.CreateAsync(user, "pass@123");
            var result = await userManager.AddToRoleAsync(user, "User");

        }
    }
}
