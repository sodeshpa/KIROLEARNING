using D4HSE.Services.Services;
using Microsoft.AspNetCore.Mvc;

namespace D4HSE.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class RiskController : ControllerBase
{
    private readonly IncidentService _svc;

    public RiskController(IncidentService svc) => _svc = svc;

    /// <summary>Returns incident summary for a given filter.</summary>
    [HttpGet("incidents/summary")]
    public async Task<IActionResult> GetIncidentSummary(
        [FromQuery] Guid? siteId,
        [FromQuery] Guid? assetId,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to)
    {
        var summary = await _svc.GetIncidentSummaryAsync(siteId, assetId, from, to);
        return Ok(summary);
    }

    /// <summary>Returns near-miss summary for a given filter.</summary>
    [HttpGet("near-misses/summary")]
    public async Task<IActionResult> GetNearMissSummary(
        [FromQuery] Guid? siteId,
        [FromQuery] Guid? assetId,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to)
    {
        var summary = await _svc.GetNearMissSummaryAsync(siteId, assetId, from, to);
        return Ok(summary);
    }

    /// <summary>Returns heatmap rows ordered by risk band descending.</summary>
    [HttpGet("heatmap")]
    public async Task<IActionResult> GetHeatmap([FromQuery] int periodDays = 30)
    {
        var heatmap = await _svc.GetRiskHeatmapAsync(periodDays);
        return Ok(heatmap);
    }

    /// <summary>Returns composite risk score for a site.</summary>
    [HttpGet("score/{siteId:guid}")]
    public async Task<IActionResult> GetRiskScore(Guid siteId)
    {
        var score = await _svc.GetSiteRiskScoreAsync(siteId);
        return Ok(score);
    }
}
