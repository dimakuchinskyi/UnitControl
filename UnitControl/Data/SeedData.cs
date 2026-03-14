﻿using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using UnitControl.Models;

namespace UnitControl.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(ApplicationDbContext db, RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            if (!await roleManager.RoleExistsAsync("admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("admin"));
            }
            if (!await roleManager.RoleExistsAsync("user"))
            {
                await roleManager.CreateAsync(new IdentityRole("user"));
            }
            
            var adminEmail = "admin@example.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail };
                await userManager.CreateAsync(admin, "Password123!");
                await userManager.AddToRoleAsync(admin, "admin");
            }
            if (!db.Categories.Any())
            {
                db.Categories.Add(new Category { Name = "Default" });
            }
            if (!db.Suppliers.Any())
            {
                db.Suppliers.Add(new Supplier { Name = "Default Supplier", ContactEmail = "supplier@example.com" });
            }
            if (!db.Locations.Any())
            {
                db.Locations.Add(new Location { Code = "MAIN", Description = "Головний склад" });
                db.Locations.Add(new Location { Code = "STORE1", Description = "Магазин №1" });
            }
            await db.SaveChangesAsync();

            if (!db.Products.Any())
            {
                var cat = db.Categories.FirstOrDefault();
                var sup = db.Suppliers.FirstOrDefault();
                var loc = db.Locations.FirstOrDefault();
                db.Products.Add(new Product
                {
                    Name = "Sample Product",
                    SKU = "SAMPLE-001",
                    UnitPrice = 9.99m,
                    QuantityOnHand = 100,
                    Category = cat,
                    Supplier = sup,
                    Location = loc,
                });
                await db.SaveChangesAsync();
            }
        }
    }
}
