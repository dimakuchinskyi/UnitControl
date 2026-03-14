using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UnitControl.Data;
using UnitControl.Models;

namespace UnitControl.Pages.Categories
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public Category Category { get; set; } = new Category();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();
            if (Category.Id == Guid.Empty) Category.Id = Guid.NewGuid();
            _context.Categories.Add(Category);
            await _context.SaveChangesAsync();
            return RedirectToPage("/Categories/Index");
        }
    }
}
