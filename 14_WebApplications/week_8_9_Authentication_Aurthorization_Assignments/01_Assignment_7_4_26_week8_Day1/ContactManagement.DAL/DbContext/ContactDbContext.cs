using Microsoft.EntityFrameworkCore;
using ContactManagement.DAL.Models;

namespace ContactManagement.DAL.DbContext
{
    public class ContactDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public ContactDbContext(DbContextOptions<ContactDbContext> options) : base(options)
        {
        }

        public DbSet<ContactInfo> Contacts { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Company Data
            modelBuilder.Entity<Company>().HasData(
                new Company { CompanyId = 1, CompanyName = "Tech Solutions" },
                new Company { CompanyId = 2, CompanyName = "Global Services" }
            );

            // Seed Department Data
            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, DepartmentName = "IT" },
                new Department { DepartmentId = 2, DepartmentName = "HR" },
                new Department { DepartmentId = 3, DepartmentName = "Finance" }
            );

            // Seed Admin User (Optional)
            // Password: Admin@123 (hashed)
            // Note: In real app, we should use a proper hasher. For this exercise, I'll just store a string.
            // But let's assume hash is literal for now.
        }
    }
}
