using Microsoft.AspNetCore.Mvc;

namespace Patenmatch.WebApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class VersionController : ControllerBase
{
    [HttpGet]
    public IActionResult Get([FromServices] ApiConfig apiConfig)
    {
        return Ok(apiConfig.AppVersion);
    }
}
