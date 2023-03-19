using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Patenmatch.WebApi;

/**
 * Protects an API route against an API_KEY header
 */
[AttributeUsage(validOn: AttributeTargets.Class | AttributeTargets.Method)]
public class ApiKeyAttribute : Attribute, IAsyncAuthorizationFilter
{
    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue("API_KEY", out var extractedApiKey))
        {
            context.Result = new ContentResult()
            {
                StatusCode = 401,
                Content = "API_KEY header not set"
            };
            return Task.CompletedTask;
        }

        var apiConfig = context.HttpContext.RequestServices.GetRequiredService<ApiConfig>();

        if (!apiConfig.ApiKey.Equals(extractedApiKey))
        {
            context.Result = new ContentResult()
            {
                StatusCode = 401,
                Content = "Invalid API_KEY",
            };
            return Task.CompletedTask;
        }

        return Task.CompletedTask;
    }
}
