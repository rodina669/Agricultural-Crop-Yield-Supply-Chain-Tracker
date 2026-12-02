using CropManagement.DAL.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.DAL.Database
{
    public class CropManagementDbContext : IdentityDbContext<ApplicationUser>
    {
            public CropManagementDbContext(DbContextOptions<CropManagementDbContext> options)
                : base(options)
            {
            }

            public DbSet<Farm> Farms { get; set; }

            public DbSet<Crop> Crops { get; set; }

            public DbSet<CareOperation> CareOperations { get; set; }

            public DbSet<HarvestRecord> HarvestRecords { get; set; }

            public DbSet<Distributor> Distributors { get; set; }

            public DbSet<Distribution> Distributions { get; set; }
            public DbSet<ApprovalRequest> ApprovalRequests { get; set; }
            public DbSet<Notification> Notifications { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Farm>().HasQueryFilter(e => e.IsDelete != true);
            modelBuilder.Entity<Crop>().HasQueryFilter(e => e.IsDelete != true);
            modelBuilder.Entity<CareOperation>().HasQueryFilter(e => e.IsDelete != true);
            modelBuilder.Entity<HarvestRecord>().HasQueryFilter(e => e.IsDelete != true);
            modelBuilder.Entity<Distributor>().HasQueryFilter(e => e.IsDelete != true);
            modelBuilder.Entity<Distribution>().HasQueryFilter(e => e.IsDelete != true);

            modelBuilder.Entity<Farm>().Property(e => e.Area).HasPrecision(18, 2);
            modelBuilder.Entity<HarvestRecord>().Property(e => e.Quantity).HasPrecision(18, 2);
            modelBuilder.Entity<Distribution>().Property(e => e.Quantity).HasPrecision(18, 2);
            modelBuilder.Entity<Farm>().Property(e => e.Latitude).HasPrecision(18, 6);
            modelBuilder.Entity<Farm>().Property(e => e.Longitude).HasPrecision(18, 6);
            modelBuilder.Entity<Distributor>().Property(e => e.Latitude).HasPrecision(18, 6);
            modelBuilder.Entity<Distributor>().Property(e => e.Longitude).HasPrecision(18, 6);
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            ApplyAuditInfo();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            ApplyAuditInfo();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void ApplyAuditInfo()
        {
            var now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<AdminConfiguration>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreateOn = now;
                    entry.Entity.IsDelete ??= false;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Property(e => e.CreateOn).IsModified = false;
                    entry.Property(e => e.CreateUser).IsModified = false;
                    entry.Entity.ModifiedOn = now;
                }
            }
        }
    }
}