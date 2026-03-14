using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UnitControl.Data;
using UnitControl.Models;
using Microsoft.EntityFrameworkCore;

namespace UnitControl.Pages.Categories
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EditModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public Category Category { get; set; } = new Category();

        public async Task<IActionResult> OnGetAsync(System.Guid id)
        {
            Category = await _context.Categories.FindAsync(id);
            if (Category == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            _context.Categories.Update(Category);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Categories/Index");
        }
    }
}
