using Microsoft.EntityFrameworkCore;
using UnitControl.Data;
using UnitControl.Features.Products.Pages;
using UnitControl.Models;
using Xunit;

namespace UnitControl.Tests.UnitTests
{
    public class ProductPageModelTests
    {
        private ApplicationDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task CreatePageModel_AddsProduct()
        {
            var dbName = Guid.NewGuid().ToString();
            using (var ctx = CreateContext(dbName))
            {
                var page = new CreateModel(ctx);
                page.Product = new Product { Id = Guid.NewGuid(), Name = "PM Test", SKU = "PM1", UnitPrice = 1.0m, QuantityOnHand = 1, CategoryId = Guid.NewGuid() };
                var result = await page.OnPostAsync();
                Assert.True(ctx.Products.Any(p => p.Name == "PM Test"));
            }
        }

        [Fact]
        public async Task EditPageModel_UpdatesProduct()
        {
            var dbName = Guid.NewGuid().ToString();
            var id = Guid.NewGuid();
            using (var ctx = CreateContext(dbName))
            {
                ctx.Products.Add(new Product { Id = id, Name = "Old", SKU = "OLD", UnitPrice = 2.0m, QuantityOnHand = 2, CategoryId = Guid.NewGuid() });
                await ctx.SaveChangesAsync();
            }

            using (var ctx = CreateContext(dbName))
            {
                var page = new EditModel(ctx);
                page.Product = new Product { Id = id, Name = "New", SKU = "NEW", UnitPrice = 3.0m, QuantityOnHand = 4, CategoryId = Guid.NewGuid() };
                var result = await page.OnPostAsync();

                var p = await ctx.Products.FindAsync(id);
                Assert.Equal("New", p!.Name);
                Assert.Equal(3.0m, p.UnitPrice);
            }
        }
    }
}
