using BuddyBackendApi.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BuddyBackendApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class MatchQuery : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("hello");
    }

    [HttpPost]
    public IActionResult CreateMatchQuery(CreateMatchQueryInput queryInput)
    {
        return Ok(queryInput);
    }
}
