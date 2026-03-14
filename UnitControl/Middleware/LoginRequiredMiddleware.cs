using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace UnitControl.Middleware
{
    public class LoginRequiredMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string[] _allowlist = new[] {
            "/", "/Index", "/Home", "/Privacy", "/favicon.ico",
            "/Identity/Account/Login", "/Identity/Account/Register", "/Identity/Account/AccessDenied",
            "/css/", "/js/", "/lib/"
        };

        public LoginRequiredMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value ?? string.Empty;
            bool allowed = _allowlist.Any(a => path.StartsWith(a, StringComparison.OrdinalIgnoreCase));

            if (!context.User?.Identity?.IsAuthenticated ?? true)
            {
                if (!allowed)
                {
                    context.Response.Redirect("/Identity/Account/Login?ReturnUrl=" + System.Net.WebUtility.UrlEncode(path));
                    return;
                }
            }

            await _next(context);
        }
    }
}
