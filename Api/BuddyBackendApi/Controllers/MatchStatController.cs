using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;
using BuddyBackendApi.DomainServices.Repositories.Mentees;
using BuddyBackendApi.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BuddyBackendApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/match_stat")]
[ApiVersion("1.0")]
public class MatchStatController : ControllerBase
{
    private readonly IMatchStatRepository _matchStatRepository;

    public MatchStatController(IMatchStatRepository matchStatRepository)
    {
        _matchStatRepository = matchStatRepository;
    }

    /**
     * Create a new match stat. This is only to inject values from integration testing.
     */
    [HttpPost]
    [ApiKey]
    [TypeFilter(typeof(DevEnvOnlyAttribute))]
    public async Task<IActionResult> Create(CreateMatchStatInput matchStatInput)
    {
        // We only pass a subset of values here to keep the API simple
        var matchStat = new MatchStat(Guid.NewGuid(), matchStatInput.FirstName!, matchStatInput.LastName!,
            matchStatInput.Email!, new GeoPosition(0, 0), TargetGroup.Families, Language.English,
            "", "", matchStatInput.MatchedOrganizationId)
        {
            CreatedAt = matchStatInput.CreatedAt!.Value,
        };

        await _matchStatRepository.Create(matchStat);
        return Ok(new
        {
            id = matchStat.Id,
        });
    }

    [HttpDelete("{id:guid}")]
    [ApiKey]
    [TypeFilter(typeof(DevEnvOnlyAttribute))]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _matchStatRepository.Delete(id);
        return Ok();
    }
}
