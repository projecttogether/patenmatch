using BuddyBackendApi.ApplicationServices.Interfaces;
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
    private readonly ITemplateService _templateService;

    public QaController(QaProcessService qaProcessService, ITemplateService templateService)
    {
        _qaProcessService = qaProcessService;
        _templateService = templateService;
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
            var matchStat = await _qaProcessService.ValidateAnswerAndStoreResult(token, contacted);

            var renderedHtml = _templateService.RenderTemplate(
                contacted ? "Web/QaResultContacted.html.liquid" : "Web/QaResultNotContacted.html.liquid",
                matchStat.Language, RenderMode.Html);
            return Content(renderedHtml, "text/html");
        }
        catch (InvalidTokenException)
        {
            return BadRequest("invalid token");
        }
    }
}
