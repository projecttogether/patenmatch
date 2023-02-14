using BuddyBackendApi.ApplicationServices.Interfaces;
using BuddyBackendApi.ApplicationServices.Services;
using BuddyBackendApi.ApplicationServices.Services.Mentees;
using BuddyBackendApi.DomainServices.Repositories;
using BuddyBackendApi.DomainServices.Services;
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
    private readonly IOrganizationRepository _organizationRepository;
    private readonly NotContactedService _notContactedService;

    public QaController(QaProcessService qaProcessService, ITemplateService templateService,
        IOrganizationRepository organizationRepository, NotContactedService notContactedService)
    {
        _qaProcessService = qaProcessService;
        _templateService = templateService;
        _organizationRepository = organizationRepository;
        _notContactedService = notContactedService;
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
            var matchStat = await _qaProcessService.ProcessAnswer(token, contacted);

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

    [HttpGet("not_contacted")]
    [ApiKey]
    public async Task<IActionResult> GetNotContactedEntries()
    {
        var entries = await _notContactedService.GetNotContactedEntries();
        return Ok(entries.Select(entry => new NotContactedEntryOutput()
        {
            LastMatchDate = entry.LastMatchDate,
            NumOpen = entry.NumOpen,
            NumTotal = entry.NumTotal,
            OrganizationId = entry.Organization?.Id,
            OrganizationName = entry.Organization?.Name,
        }));
    }

    [HttpGet("not_contacted/{orgId:Guid}")]
    [ApiKey]
    public async Task<IActionResult> GetNotContactedEntriesByOrg(Guid orgId)
    {
        var organization = await _organizationRepository.FindById(orgId);
        if (organization == null)
            return NotFound("organization not found");

        var matchStats = await _notContactedService.GetNotContactedEntriesByOrganization(organization.Id);
        return Ok(matchStats.Select(matchStat => new MatchStatOutput()
        {
            CreatedAt = matchStat.CreatedAt,
            QaResolved = matchStat.QaResolved,
        }));
    }

    [HttpPut("not_contacted/{orgId:Guid}/resolve")]
    [ApiKey]
    public async Task<IActionResult> MarkNotContactedAsResolved(Guid orgId)
    {
        var organization = await _organizationRepository.FindById(orgId);
        if (organization == null)
            return NotFound("organization not found");

        await _notContactedService.MarkAllNotContactedAsResolved(organization.Id);
        return Ok();
    }
}
