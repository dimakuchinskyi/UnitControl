using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace UnitControl.Extensions
{
    public static class StaticAssetsExtensions
    {
        public static WebApplication MapStaticAssets(this WebApplication app)
        {
            return app;
        }

        public static PageActionEndpointConventionBuilder WithStaticAssets(this PageActionEndpointConventionBuilder builder)
        {
            return builder;
        }
    }
}
