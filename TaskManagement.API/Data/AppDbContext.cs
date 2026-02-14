using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskManagement.API.Models;

namespace TaskManagement.API.Data
{
    public class AppDbContext : IdentityDbContext
    {

        public AppDbContext(
            DbContextOptions options) : base(options)
        {

        }

        public DbSet<ATask> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //var roles = new List<IdentityRole>
            //{
            //    new IdentityRole
            //    {
            //        Id = "ec9f7c4d-88c0-4ef6-97c3-6928134cf88f",
            //        ConcurrencyStamp = "ec9f7c4d-88c0-4ef6-97c3-6928134cf88f",
            //        Name = "User",
            //        NormalizedName = "User".ToUpper()
            //    },
            //    new IdentityRole
            //    {
            //        Id = "301bd3c2-a633-472a-8013-d101e80fc62e",
            //        ConcurrencyStamp= "301bd3c2-a633-472a-8013-d101e80fc62e",
            //        Name = "Admin",
            //        NormalizedName = "Admin".ToUpper()
            //    }
            //};

            //var users = new List<IdentityUser> {
            //    new IdentityUser
            //    {
            //        Id = "d1bfbf8e-9c3a-4c5e-9b2a-1f0e5c6d7a8b",
            //        UserName = "admin",
            //        NormalizedUserName = "admin".ToUpper(),
            //        Email = "admin@tasks.com",
            //        NormalizedEmail = "admin@tasks.com".ToUpper(),
            //        PasswordHash = new PasswordHasher<IdentityUser>().HashPassword(null, "Admin@123")
            //    },
            //    new IdentityUser
            //    {
            //        Id = "a2c3d4e5-6f7g-8h9i-0j1k-2l3m4n5o6p7q",
            //        UserName = "user",
            //        NormalizedUserName = "user".ToUpper(),
            //        Email = "user@tasks.com",
            //        NormalizedEmail = "user@tasks.com".ToUpper(),
            //        PasswordHash = new PasswordHasher<IdentityUser>().HashPassword(null, "User@123")
            //    }
            //};

            //userManager.AddToRoleAsync(users.Where(u => u.UserName == "admin").First(), "Admin");
            //userManager.AddToRoleAsync(users.Where(u => u.UserName == "user").First(), "User");

            var tasks = new List<Models.ATask>
            {
                new Models.ATask
                {
                    Id = Guid.NewGuid(),
                    Title = "Sample Task 1",
                    Description = "This is a sample task.",
                    IsCompleted = false,
                    AssignedToId = null
                },
                new Models.ATask
                {
                    Id = Guid.NewGuid(),
                    Title = "Another Task 2",
                    Description = "This is another sample task.",
                    IsCompleted = false,
                    AssignedToId = null
                },
                new Models.ATask
                {
                    Id = Guid.NewGuid(),
                    Title = "Unassigned Task",
                    Description = "task with no user assigned.",
                    IsCompleted = false,
                    AssignedToId = null
                }
            };

            builder.Entity<Models.ATask>().HasData(tasks);
            
            //builder.Entity<IdentityRole>().HasData(roles);
            //builder.Entity<IdentityUser>().HasData(users);
        }

    }
}
