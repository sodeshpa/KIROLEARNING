using D4HSE.Services.Services;
using Microsoft.AspNetCore.Mvc;

namespace D4HSE.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class BarriersController : ControllerBase
{
    private readonly BarrierService _svc;

    public BarriersController(BarrierService svc) => _svc = svc;

    /// <summary>Returns ranked barriers filtered by site and/or asset.</summary>
    [HttpGet]
    public async Task<IActionResult> GetBarriers(
        [FromQuery] Guid? siteId,
        [FromQuery] Guid? assetId)
    {
        var barriers = await _svc.GetBarriersAsync(siteId, assetId);
        return Ok(barriers);
    }

    /// <summary>Returns barriers where status has worsened since the previous observation.</summary>
    [HttpGet("degraded")]
    public async Task<IActionResult> GetDegraded([FromQuery] Guid? siteId)
    {
        var barriers = await _svc.GetDegradedBarriersAsync(siteId);
        return Ok(barriers);
    }

    /// <summary>Returns health trend observations for a single barrier.</summary>
    [HttpGet("{barrierId:guid}/trend")]
    public async Task<IActionResult> GetTrend(
        Guid barrierId,
        [FromQuery] int periodDays = 30)
    {
        var trend = await _svc.GetBarrierTrendAsync(barrierId, periodDays);
        return Ok(trend);
    }
}
