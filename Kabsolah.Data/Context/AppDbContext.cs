using Kabsolah.Core.Entities;
using Kabsolah.Core.Identity;
using Kabsolah.Data.Configurations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Kabsolah.Data.Context
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<string>, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Pharmacy> Pharmacies { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // تطبيق Configuration Classes
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Data Seeding
            SeedRoles(builder);
            SeedAdminUser(builder);
        }

        private void SeedRoles(ModelBuilder builder)
        {
            builder.Entity<IdentityRole<string>>().HasData(
                new IdentityRole<string> { Id = "1", Name = "Moderator", NormalizedName = "MODERATOR" }
            );
        }

        private void SeedAdminUser(ModelBuilder builder)
        {
            var adminId = "a1b2c3d4-e5f6-7890-g1h2-i3j4k5l6m7n8";
            var passwordHasher = new PasswordHasher<ApplicationUser>();

            var admin = new ApplicationUser
            {
                Id = adminId,
                UserName = "admin@kabsolah.com",
                Email = "admin@kabsolah.com",
                EmailConfirmed = true,
                FullName = "مدير كبسولة",
                CreatedAt = DateTime.UtcNow
            };
            admin.PasswordHash = passwordHasher.HashPassword(admin, "Password123!");

            builder.Entity<ApplicationUser>().HasData(admin);

            // ربط المدير بدور Moderator
            builder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string>
                {
                    UserId = adminId,
                    RoleId = "1"
                });
        }
    }
}

