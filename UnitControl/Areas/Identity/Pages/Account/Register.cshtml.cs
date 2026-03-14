using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UnitControl.Models;

namespace UnitControl.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public RegisterModel(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public string ReturnUrl { get; set; } = "/";

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = null!;

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; } = null!;

            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessage = "Паролі не співпадають.")]
            public string ConfirmPassword { get; set; } = null!;
        }

        public void OnGet(string returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");

            if (Input == null) Input = new InputModel();

            if (string.IsNullOrEmpty(Input.Email))
            {
                var v = Request.Form["Input.Email"].FirstOrDefault();
                if (string.IsNullOrWhiteSpace(v)) v = Request.Form["Email"].FirstOrDefault();
                Input.Email = v ?? string.Empty;
            }
            if (string.IsNullOrEmpty(Input.Password))
            {
                var v = Request.Form["Input.Password"].FirstOrDefault();
                if (string.IsNullOrWhiteSpace(v)) v = Request.Form["Password"].FirstOrDefault();
                Input.Password = v ?? string.Empty;
            }
            if (string.IsNullOrEmpty(Input.ConfirmPassword))
            {
                var v = Request.Form["Input.ConfirmPassword"].FirstOrDefault();
                if (string.IsNullOrWhiteSpace(v)) v = Request.Form["ConfirmPassword"].FirstOrDefault();
                Input.ConfirmPassword = v ?? string.Empty;
            }

            TryValidateModel(Input, "Input");
            if (!ModelState.IsValid) return Page();

            var user = new ApplicationUser { UserName = Input.Email, Email = Input.Email };
            var result = await _userManager.CreateAsync(user, Input.Password);
            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                return LocalRedirect(returnUrl);
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return Page();
        }
    }
}
