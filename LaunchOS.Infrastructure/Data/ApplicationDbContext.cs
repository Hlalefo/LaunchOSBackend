using Microsoft.EntityFrameworkCore;
using LaunchOS.Domain.Entities;

namespace LaunchOS.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Tenant> Tenants { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<Interview> Interviews { get; set; }
        public DbSet<Proposal> Proposals { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Global query filters
            modelBuilder.Entity<User>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Tenant>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Company>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<Contact>().HasQueryFilter(e => !e.IsDeleted);
            modelBuilder.Entity<JobApplication>().HasQueryFilter(e => !e.IsDeleted);

            // Relationships
            modelBuilder.Entity<Contact>()
                .HasOne(c => c.Company)
                .WithMany(c => c.Contacts)
                .HasForeignKey(c => c.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Interview>()
                .HasOne(i => i.JobApplication)
                .WithMany(j => j.Interviews)
                .HasForeignKey(i => i.JobApplicationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Proposal>()
                .HasOne(p => p.Company)
                .WithMany(c => c.Proposals)
                .HasForeignKey(p => p.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Company>()
                .HasIndex(c => new { c.TenantId, c.Name })
                .IsUnique();

            modelBuilder.Entity<JobApplication>()
                .HasIndex(j => new { j.TenantId, j.Status });

            // Seed data
            modelBuilder.Entity<Tenant>().HasData(
                new Tenant
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "Default Tenant",
                    SubscriptionTier = "Free",
                    MaxUsers = 1,
                    MaxProjects = 5,
                    CreatedAt = DateTime.UtcNow
                }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Email = "demo@launchos.com",
                    FirstName = "Demo",
                    LastName = "User",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Demo123!"),
                    Role = "Admin",
                    TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}