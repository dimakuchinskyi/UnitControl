using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using UnitControl.Data;
using UnitControl.Models;

namespace UnitControl.Pages.Products
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
            Product = new Product();
        }

        [BindProperty]
        public Product Product { get; set; }

        public List<SelectListItem> CategoryOptions { get; set; } = new();
        public List<SelectListItem> SupplierOptions { get; set; } = new();
        public List<SelectListItem> LocationOptions { get; set; } = new();

        public void OnGet()
        {
            CategoryOptions = _context.Categories
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();

            SupplierOptions = _context.Suppliers
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name })
                .ToList();

            LocationOptions = _context.Locations
                .Select(l => new SelectListItem { Value = l.Id.ToString(), Text = l.Code })
                .ToList();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                OnGet();
                return Page();
            }
            
            var category = await _context.Categories.FindAsync(Product.CategoryId);
            if (category == null)
            {
                ModelState.AddModelError("Product.CategoryId", "Оберіть коректну категорію.");
                OnGet();
                return Page();
            }
            
            if (Product.SupplierId == Guid.Empty)
            {
                Product.SupplierId = null;
            }
            else if (Product.SupplierId.HasValue)
            {
                var supplier = await _context.Suppliers.FindAsync(Product.SupplierId.Value);
                if (supplier == null)
                {
                    ModelState.AddModelError("Product.SupplierId", "Оберіть коректного постачальника.");
                    OnGet();
                    return Page();
                }
            }
            
            if (Product.LocationId == Guid.Empty)
            {
                Product.LocationId = null;
            }
            else if (Product.LocationId.HasValue)
            {
                var location = await _context.Locations.FindAsync(Product.LocationId.Value);
                if (location == null)
                {
                    ModelState.AddModelError("Product.LocationId", "Оберіть коректну локацію.");
                    OnGet();
                    return Page();
                }
                Product.Location = location;
            }
            
            if (Product.Id == Guid.Empty)
            {
                Product.Id = Guid.NewGuid();
            }
            
            Product.Category = category;
            if (Product.SupplierId.HasValue)
            {
                Product.Supplier = await _context.Suppliers.FindAsync(Product.SupplierId.Value);
            }

            _context.Products.Add(Product);
            await _context.SaveChangesAsync();
            return RedirectToPage("/Products/Index");
        }
    }
}
