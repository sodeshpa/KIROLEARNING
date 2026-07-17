using D4HSE.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace D4HSE.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class SitesController : ControllerBase
{
    private readonly HseDbContext _db;

    public SitesController(HseDbContext db) => _db = db;

    /// <summary>Returns all sites.</summary>
    [HttpGet]
    public async Task<IActionResult> GetSites()
    {
        var sites = await _db.Sites
            .OrderBy(s => s.SiteName)
            .Select(s => new { s.SiteId, s.SiteName, s.Region, s.Country })
            .ToListAsync();
        return Ok(sites);
    }

    /// <summary>Returns assets for a given site.</summary>
    [HttpGet("{siteId:guid}/assets")]
    public async Task<IActionResult> GetAssets(Guid siteId)
    {
        var assets = await _db.Assets
            .Where(a => a.SiteId == siteId)
            .OrderBy(a => a.AssetName)
            .Select(a => new { a.AssetId, a.AssetName, a.AssetType })
            .ToListAsync();
        return Ok(assets);
    }
}
