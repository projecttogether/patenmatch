using Microsoft.AspNetCore.Mvc;

namespace Patenmatch.WebApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class AuthController : ControllerBase
{
    [ApiKey]
    [HttpGet("verify")]
    public IActionResult VerifyAuth()
    {
        // [ApiKey] attribute verifies correct header
        // so if this code is reached, the auth has always been successful.
        return Ok();
    }
}
