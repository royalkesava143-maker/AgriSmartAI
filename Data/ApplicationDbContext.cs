using Microsoft.EntityFrameworkCore;
using AgriSmartAI.Models;

namespace AgriSmartAI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Crop> Crops => Set<Crop>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Crop>()
                .Property(c => c.Price)
                .HasPrecision(18, 2);
        }
    }
}