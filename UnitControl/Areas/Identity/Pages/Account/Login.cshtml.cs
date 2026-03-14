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
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;

        public LoginModel(SignInManager<ApplicationUser> signInManager)
        {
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

            public bool RememberMe { get; set; }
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
            // RememberMe
            if (!Input.RememberMe)
            {
                var rm = Request.Form["Input.RememberMe"].FirstOrDefault();
                if (string.IsNullOrWhiteSpace(rm)) rm = Request.Form["RememberMe"].FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(rm) && (rm == "on" || rm == "true")) Input.RememberMe = true;
            }

            TryValidateModel(Input, "Input");

            if (!ModelState.IsValid) return Page();

            var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                return LocalRedirect(returnUrl);
            }

            ModelState.AddModelError(string.Empty, "Невірний логін або пароль.");
            return Page();
        }
    }
}
