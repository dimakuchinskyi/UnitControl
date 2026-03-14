using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using UnitControl.Data;
using UnitControl.Models;
using Microsoft.AspNetCore.Mvc;

namespace UnitControl.Pages.Suppliers
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexModel(ApplicationDbContext context) => _context = context;

        public IList<Supplier> Suppliers { get; set; } = new List<Supplier>();

        public async Task OnGetAsync()
        {
            Suppliers = await _context.Suppliers.AsNoTracking().ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(System.Guid id)
        {
            if (id == default) return BadRequest();
            var s = await _context.Suppliers.FindAsync(id);
            if (s == null) return NotFound();

            _context.Suppliers.Remove(s);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}
