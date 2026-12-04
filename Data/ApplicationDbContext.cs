using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AgriSmartAI.Models;

namespace AgriSmartAI.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Crop> Crops => Set<Crop>();

        public DbSet<CropOrder> CropOrders => Set<CropOrder>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Crop>()
                .Property(c => c.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Crop>()
                .HasOne(c => c.Farmer)
                .WithMany()
                .HasForeignKey(c => c.FarmerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CropOrder>(entity =>
            {
                entity.HasIndex(o => new { o.BuyerId, o.RequestId })
                    .IsUnique().HasFilter("[RequestId] IS NOT NULL");

                entity.Property(o => o.UnitPrice)
                    .HasPrecision(18, 2);

                entity.Property(o => o.TotalAmount)
                    .HasPrecision(28, 2);

                entity.HasOne(o => o.Crop)
                    .WithMany()
                    .HasForeignKey(o => o.CropId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(o => o.Buyer)
                    .WithMany()
                    .HasForeignKey(o => o.BuyerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(o => o.Farmer)
                    .WithMany()
                    .HasForeignKey(o => o.FarmerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(o => new
                {
                    o.BuyerId,
                    o.CreatedAt
                });

                entity.HasIndex(o => new
                {
                    o.FarmerId,
                    o.Status
                });

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_CropOrders_Quantity",
                        "[Quantity] > 0");

                    t.HasCheckConstraint(
                        "CK_CropOrders_UnitPrice",
                        "[UnitPrice] > 0");

                    t.HasCheckConstraint(
                        "CK_CropOrders_TotalAmount",
                        "[TotalAmount] = [Quantity] * [UnitPrice]");

                    t.HasCheckConstraint(
                        "CK_CropOrders_Status",
                        "[Status] IN (0, 1, 2, 3)");

                    t.HasCheckConstraint(
                        "CK_CropOrders_DifferentUsers",
                        "[BuyerId] <> [FarmerId]");
                });
            });
        }
    }
}