using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UnitControl.Data;
using UnitControl.Models;

namespace UnitControl.Pages.Products
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
            Product = new Product();
        }

        [BindProperty]
        public Product Product { get; set; }

        public List<SelectListItem> CategoryOptions { get; set; } = new();
        public List<SelectListItem> SupplierOptions { get; set; } = new();
        public List<SelectListItem> LocationOptions { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(System.Guid id)
        {
            Product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.Location)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (Product == null) return NotFound();

            CategoryOptions = _context.Categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToList();
            SupplierOptions = _context.Suppliers.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name }).ToList();
            LocationOptions = _context.Locations.Select(l => new SelectListItem { Value = l.Id.ToString(), Text = l.Code }).ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                CategoryOptions = _context.Categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToList();
                SupplierOptions = _context.Suppliers.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name }).ToList();
                LocationOptions = _context.Locations.Select(l => new SelectListItem { Value = l.Id.ToString(), Text = l.Code }).ToList();
                return Page();
            }

            _context.Attach(Product).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return RedirectToPage("/Products/Index");
        }
    }
}
