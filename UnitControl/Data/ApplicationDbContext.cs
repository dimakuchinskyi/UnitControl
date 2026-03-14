using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UnitControl.Models;

namespace UnitControl.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<Location> Locations => Set<Location>();
        public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Product>(eb =>
            {
                eb.HasIndex(p => p.SKU).IsUnique(false);
                eb.Property(p => p.UnitPrice).HasPrecision(18, 2);
                eb.Property(p => p.RowVersion).IsRowVersion();

                eb.HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
                eb.HasOne(p => p.Supplier).WithMany(s => s.SuppliedProducts).HasForeignKey(p => p.SupplierId).OnDelete(DeleteBehavior.SetNull);
                eb.HasOne(p => p.Location).WithMany(l => l.StoredProducts).HasForeignKey(p => p.LocationId).OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<Category>(eb =>
            {
                eb.HasIndex(c => c.Name);
                eb.HasOne(c => c.ParentCategory).WithMany().HasForeignKey(c => c.ParentCategoryId).OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Supplier>(eb =>
            {
                eb.HasIndex(s => s.Name);
            });

            builder.Entity<Location>(eb =>
            {
                eb.HasIndex(l => l.Code).IsUnique();
            });

            builder.Entity<InventoryTransaction>(eb =>
            {
                eb.HasOne(t => t.Product).WithMany().HasForeignKey(t => t.ProductId).OnDelete(DeleteBehavior.Cascade);
                eb.HasOne(t => t.CreatedBy).WithMany().HasForeignKey(t => t.CreatedById).OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
