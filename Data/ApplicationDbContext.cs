using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SystemForManagingHotel.Models;

namespace SystemForManagingHotel.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entityEntry in entries)
            {
                var createdAtProperty = entityEntry.Properties.FirstOrDefault(p => p.Metadata.Name == "CreatedAt");
                var updatedAtProperty = entityEntry.Properties.FirstOrDefault(p => p.Metadata.Name == "UpdatedAt");

                if (entityEntry.State == EntityState.Added)
                {
                    if (createdAtProperty != null && createdAtProperty.CurrentValue == null)
                    {
                        createdAtProperty.CurrentValue = DateTime.UtcNow;
                    }
                }

                if (updatedAtProperty != null)
                {
                    updatedAtProperty.CurrentValue = DateTime.UtcNow;
                }
            }
        }
    }
}
