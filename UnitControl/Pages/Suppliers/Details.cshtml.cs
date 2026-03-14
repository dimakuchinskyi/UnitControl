using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using UnitControl.Data;
using UnitControl.Models;

namespace UnitControl.Pages.Suppliers
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DetailsModel(ApplicationDbContext context) => _context = context;

        public Supplier Supplier { get; set; } = new Supplier();

        public async Task<IActionResult> OnGetAsync(System.Guid id)
        {
            Supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.Id == id);
            if (Supplier == null) return NotFound();
            return Page();
        }
    }
}
