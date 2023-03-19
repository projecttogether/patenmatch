using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Patenmatch.WebApi;

/**
 * Only exposes an API in the staging environment
 */
public class StagingEnvOnlyAttribute : ActionFilterAttribute
{
    private readonly IWebHostEnvironment _environment;

    public StagingEnvOnlyAttribute(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (!_environment.IsStaging() && !_environment.IsDevelopment())
        {
            context.Result = new NotFoundResult();
            return;
        }

        base.OnActionExecuting(context);
    }
}
