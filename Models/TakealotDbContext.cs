using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;

namespace TakealotAdminPortal.Models
{
    public class TakealotDbContext : DbContext
    {
        public TakealotDbContext(DbContextOptions<TakealotDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Warehouse> Warehouses => Set<Warehouse>();
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<Vacancy> Vacancies => Set<Vacancy>();
        public DbSet<JobApplication> JobApplications => Set<JobApplication>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<User>().ToTable("Users");  
            mb.Entity<User>().HasIndex(u => u.Email).IsUnique();

            mb.Entity<Vehicle>().HasIndex(v => v.LicensePlate).IsUnique();

            base.OnModelCreating(mb);
        }

    }
}
