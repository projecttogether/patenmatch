using BuddyBackendApi.DomainServices.ApplicationServices;
using Microsoft.AspNetCore.Mvc;

namespace BuddyBackendApi.Controllers;

/// <summary>
/// Testing controller that is only available in the development environment
/// and is used by the integration tests.
/// </summary>
[ApiController]
[Route("v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[TypeFilter(typeof(DevEnvOnlyAttribute))]
public class TestingController : ControllerBase
{
    private readonly IServiceProvider _serviceProvider;

    public TestingController(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    [HttpGet("last-email")]
    public IActionResult GetLastEmail()
    {
        if (_serviceProvider.GetService<IEmailService>() is not StubEmailService stubEmailService)
            return NotFound();

        return Ok(stubEmailService.PopEmail());
    }
}
