using Microsoft.AspNetCore.Http;

namespace UnitControl.Middleware
{
    public class RoleAccessMiddleware
    {
        private readonly RequestDelegate _next;

        public RoleAccessMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async System.Threading.Tasks.Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value ?? string.Empty;
            
            if (path.StartsWith("/Admin", StringComparison.OrdinalIgnoreCase))
            {
                if (!context.User.IsInRole("admin"))
                {
                    context.Response.Redirect("/Identity/Account/AccessDenied");
                    return;
                }
            }
            
            if (path.StartsWith("/Users", StringComparison.OrdinalIgnoreCase))
            {
                if (!context.User.IsInRole("admin") && !context.User.IsInRole("user"))
                {
                    context.Response.Redirect("/Identity/Account/AccessDenied");
                    return;
                }
            }

            await _next(context);
        }
    }
}
