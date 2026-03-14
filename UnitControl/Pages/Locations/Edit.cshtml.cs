using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UnitControl.Data;
using UnitControl.Models;

namespace UnitControl.Pages.Locations
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EditModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public Location Location { get; set; } = new Location();

        public async Task<IActionResult> OnGetAsync(System.Guid id)
        {
            Location = await _context.Locations.FindAsync(id);
            if (Location == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            _context.Locations.Update(Location);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Locations/Index");
        }
    }
}
