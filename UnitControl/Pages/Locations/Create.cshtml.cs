using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UnitControl.Data;
using UnitControl.Models;

namespace UnitControl.Pages.Locations
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public Location Location { get; set; } = new Location();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            if (Location.Id == Guid.Empty) Location.Id = Guid.NewGuid();
            _context.Locations.Add(Location);
            await _context.SaveChangesAsync();
            return RedirectToPage("/Locations/Index");
        }
    }
}
