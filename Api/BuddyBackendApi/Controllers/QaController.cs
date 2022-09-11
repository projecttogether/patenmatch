using BuddyBackendApi.ApplicationServices.Services;
using BuddyBackendApi.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BuddyBackendApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class QaController : ControllerBase
{
    private readonly QaProcessService _qaProcessService;

    public QaController(QaProcessService qaProcessService)
    {
        _qaProcessService = qaProcessService;
    }

    [HttpPost("launch_process")]
    [ApiKey]
    public async Task<IActionResult> LaunchQaProcess()
    {
        var stats = await _qaProcessService.SendEmails();

        return Ok(new QaProcessStatsOutput()
        {
            NumProcessed = stats.NumProcessed,
            NumEmailsSent = stats.NumEmailsSent,
        });
    }

    // HTTP GET is semantically not correct, but we're constrained here by the email link
    [HttpGet("store_result")]
    public async Task<IActionResult> StoreQaResult([FromQuery(Name = "token")] string token,
        [FromQuery(Name = "contacted")] bool contacted)
    {
        try
        {
            await _qaProcessService.ValidateAnswerAndStoreResult(token, contacted);
            return Ok("Thank you for your feedback!"); // TODO: Use a proper HTML template here
        }
        catch (InvalidTokenException)
        {
            return BadRequest("invalid token");
        }
    }
}
