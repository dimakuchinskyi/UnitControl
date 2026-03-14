﻿using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UnitControl.Models;
using Microsoft.Extensions.Logging;

namespace UnitControl.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(SignInManager<ApplicationUser> signInManager, ILogger<LoginModel> logger)
        {
            _signInManager = signInManager;
            _logger = logger;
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
            _logger.LogDebug("Login OnPostAsync invoked. Form keys: {Keys}", Request?.Form?.Keys);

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

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Login model state invalid: {Errors}", ModelState);
                return Page();
            }

            _logger.LogDebug("Attempting sign in for {Email}, RememberMe={RememberMe}", Input.Email, Input.RememberMe);

            var result = await _signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                _logger.LogInformation("User {Email} logged in.", Input.Email);
                return LocalRedirect(returnUrl);
            }

            _logger.LogWarning("Failed login attempt for {Email}", Input.Email);
            ModelState.AddModelError(string.Empty, "Невірний логін або пароль.");
            return Page();
        }
    }
}
