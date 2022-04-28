using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Score;
using BuddyBackendApi.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BuddyBackendApi.Controllers;

[ApiController]
[Route("v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class MatchQueryController : ControllerBase
{
    // TODO: We shouldn't directly depend on that. Move it to a service.
    private readonly OverallScoreEvaluator _scoreEvaluator;

    public MatchQueryController(OverallScoreEvaluator overallScoreEvaluator)
    {
        _scoreEvaluator = overallScoreEvaluator;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok("hello");
    }

    [HttpPost]
    public IActionResult Create(CreateMatchQueryInput queryInput)
    {
        var matchQuery = new MatchQuery(new GeoPosition(queryInput.Position.Latitude, queryInput.Position.Longitude));
        var organization = new Organization("Test org", "test@example.com",
            new List<Purpose>(), new GeoPosition(0, 0), 100);

        var score = _scoreEvaluator.Evaluate(matchQuery, organization);

        return Ok(new
        {
            organization,
            score,
        });
    }
}
