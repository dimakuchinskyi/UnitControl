using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UnitControl.Data;
using UnitControl.Models;
using Microsoft.EntityFrameworkCore;

namespace UnitControl.Pages.Suppliers
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EditModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public Supplier Supplier { get; set; } = new Supplier();

        public async Task<IActionResult> OnGetAsync(System.Guid id)
        {
            Supplier = await _context.Suppliers.FindAsync(id);
            if (Supplier == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            _context.Suppliers.Update(Supplier);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Suppliers/Index");
        }
    }
}
