using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UnitControl.Data;
using UnitControl.Models;

namespace UnitControl.Pages.Suppliers
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public Supplier Supplier { get; set; } = new Supplier();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            if (Supplier.Id == Guid.Empty) Supplier.Id = Guid.NewGuid();
            _context.Suppliers.Add(Supplier);
            await _context.SaveChangesAsync();
            return RedirectToPage("/Suppliers/Index");
        }
    }
}
