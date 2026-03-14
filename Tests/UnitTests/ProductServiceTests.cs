using Microsoft.EntityFrameworkCore;
using UnitControl.Data;
using UnitControl.Models;
using Xunit;

namespace UnitControl.Tests.UnitTests
{
    public class ProductServiceTests
    {
        private ApplicationDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task Create_Read_Update_Delete_Product()
        {
            var dbName = Guid.NewGuid().ToString();

            // Create
            using (var ctx = CreateContext(dbName))
            {
                var product = new Product { Id = Guid.NewGuid(), Name = "Test", SKU = "T1", UnitPrice = 10.5m, QuantityOnHand = 5, CategoryId = Guid.NewGuid() };
                ctx.Products.Add(product);
                await ctx.SaveChangesAsync();
            }

            // Read
            using (var ctx = CreateContext(dbName))
            {
                var p = await ctx.Products.FirstOrDefaultAsync();
                Assert.NotNull(p);
                Assert.Equal("Test", p!.Name);

                // Update
                p.UnitPrice = 12.0m;
                await ctx.SaveChangesAsync();
            }

            // Verify update
            using (var ctx = CreateContext(dbName))
            {
                var p = await ctx.Products.FirstOrDefaultAsync();
                Assert.Equal(12.0m, p!.UnitPrice);

                // Delete
                ctx.Products.Remove(p);
                await ctx.SaveChangesAsync();
            }

            // Verify delete
            using (var ctx = CreateContext(dbName))
            {
                var count = await ctx.Products.CountAsync();
                Assert.Equal(0, count);
            }
        }
    }
}
