﻿using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using UnitControl.Data;
using UnitControl.Models;
using Microsoft.AspNetCore.Mvc;

namespace UnitControl.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Product> Products { get; set; } = new List<Product>();

        public async Task OnGetAsync()
        {
            Products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Location)
                .AsNoTracking()
                .ToListAsync();
        }
        
        public async Task<IActionResult> OnPostDeleteAsync(System.Guid id)
        {
            if (id == default) return BadRequest();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Products/Index");
        }
    }
}
