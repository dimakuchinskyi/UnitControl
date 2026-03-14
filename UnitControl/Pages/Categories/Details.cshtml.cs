using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using UnitControl.Data;
using UnitControl.Models;

namespace UnitControl.Pages.Categories
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DetailsModel(ApplicationDbContext context) => _context = context;

        public Category Category { get; set; } = new Category();

        public async Task<IActionResult> OnGetAsync(System.Guid id)
        {
            Category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (Category == null) return NotFound();
            return Page();
        }
    }
}
