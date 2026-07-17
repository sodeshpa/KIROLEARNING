using D4HSE.Services.Services;
using Microsoft.AspNetCore.Mvc;

namespace D4HSE.Api.Controllers;

[ApiController]
[Route("api/v1/executive")]
public class ExecutiveController : ControllerBase
{
    private readonly ExecutiveService _svc;

    public ExecutiveController(ExecutiveService svc) => _svc = svc;

    /// <summary>Returns portfolio-level KPI snapshot.</summary>
    [HttpGet("kpis")]
    public async Task<IActionResult> GetKpis()
    {
        var kpis = await _svc.GetKpisAsync();
        return Ok(kpis);
    }

    /// <summary>Returns all open critical risks across all sites.</summary>
    [HttpGet("critical-risks")]
    public async Task<IActionResult> GetCriticalRisks()
    {
        var risks = await _svc.GetOpenCriticalRisksAsync();
        return Ok(risks);
    }

    /// <summary>Returns portfolio barrier health score breakdown.</summary>
    [HttpGet("barrier-health")]
    public async Task<IActionResult> GetBarrierHealth()
    {
        var health = await _svc.GetBarrierHealthScoreAsync();
        return Ok(health);
    }

    /// <summary>Returns compliance summary across all sites.</summary>
    [HttpGet("compliance")]
    public async Task<IActionResult> GetCompliance()
    {
        var compliance = await _svc.GetComplianceSummaryAsync();
        return Ok(compliance);
    }
}
