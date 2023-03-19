using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Patenmatch.WebApi;

/**
 * Only exposes an API in the development environment
 */
public class DevEnvOnlyAttribute : ActionFilterAttribute
{
    private readonly IWebHostEnvironment _environment;

    public DevEnvOnlyAttribute(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!_environment.IsDevelopment())
        {
            context.Result = new NotFoundResult();
            return;
        }

        base.OnActionExecuting(context);
    }
}
