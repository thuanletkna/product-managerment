using Microsoft.EntityFrameworkCore;
using ProductManagement.Core.Domain.Entities;
using System.Reflection.Emit;

namespace ProductManagement.Data
{
    public class ProductManagementContext : DbContext
    {
        public ProductManagementContext(DbContextOptions<ProductManagementContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<ProductVariantOption> ProductVariantOptions { get; set; }
        public DbSet<ProductAttribute> ProductAttributes { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<PromotionItem> PromotionItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Inventory>()
                .HasKey(i => i.VariantId);

            builder.Entity<Inventory>()
                .HasOne(i => i.Variant)
                .WithOne(v => v.Inventory)
                .HasForeignKey<Inventory>(i => i.VariantId);

            builder.Entity<ProductVariant>()
                .HasOne(v => v.Inventory)
                .WithOne(i => i.Variant)
                .HasForeignKey<Inventory>(i => i.VariantId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ProductVariantOption>()
                .HasOne(o => o.Variant)
                .WithMany(v => v.Options)
                .HasForeignKey(o => o.VariantId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ProductVariantOption>()
                .HasIndex(o => new { o.VariantId, o.OptionName })
                .IsUnique();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker
               .Entries()
               .Where(e => e.State == EntityState.Added);

            foreach (var entityEntry in entries)
            {
                var dateCreatedProp = entityEntry.Entity.GetType().GetProperty("CreatedDate");
                if (entityEntry.State == EntityState.Added
                    && dateCreatedProp != null)
                {
                    dateCreatedProp.SetValue(entityEntry.Entity, DateTime.Now);
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
