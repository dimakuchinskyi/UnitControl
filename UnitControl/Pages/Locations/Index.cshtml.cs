using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using UnitControl.Data;
using UnitControl.Models;
using Microsoft.AspNetCore.Mvc;

namespace UnitControl.Pages.Locations
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexModel(ApplicationDbContext context) => _context = context;

        public IList<Location> Locations { get; set; } = new List<Location>();

        public async Task OnGetAsync()
        {
            Locations = await _context.Locations.AsNoTracking().ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(System.Guid id)
        {
            if (id == default) return BadRequest();
            var loc = await _context.Locations.FindAsync(id);
            if (loc == null) return NotFound();
            
            var hasProducts = await _context.Products.AnyAsync(p => p.LocationId == id);
            if (hasProducts)
            {
                TempData["ErrorMessage"] = "Не можна видалити локацію: до неї прив'язані товари.";
                return RedirectToPage();
            }

            _context.Locations.Remove(loc);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}
