using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using UnitControl.Data;
using UnitControl.Models;

namespace UnitControl.Pages.Locations
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DetailsModel(ApplicationDbContext context) => _context = context;

        public Location Location { get; set; } = new Location();

        public async Task<IActionResult> OnGetAsync(System.Guid id)
        {
            Location = await _context.Locations.FirstOrDefaultAsync(l => l.Id == id);
            if (Location == null) return NotFound();
            return Page();
        }
    }
}
