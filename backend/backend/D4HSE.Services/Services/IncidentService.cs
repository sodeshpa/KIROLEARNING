using D4HSE.Core.Enums;
using D4HSE.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace D4HSE.Services.Services;

public class IncidentService
{
    private readonly HseDbContext _db;

    public IncidentService(HseDbContext db) => _db = db;

    public async Task<IncidentSummaryDto> GetIncidentSummaryAsync(
        Guid? siteId, Guid? assetId, DateOnly? from, DateOnly? to)
    {
        from ??= DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-30));
        to   ??= DateOnly.FromDateTime(DateTime.UtcNow);

        var q = _db.Incidents.Where(i => i.IncidentDate >= from && i.IncidentDate <= to);
        if (siteId.HasValue)  q = q.Where(i => i.SiteId  == siteId.Value);
        if (assetId.HasValue) q = q.Where(i => i.AssetId == assetId.Value);

        var all = await q.ToListAsync();
        return new IncidentSummaryDto
        {
            Total    = all.Count,
            Critical = all.Count(i => i.Severity == Severity.Critical),
            High     = all.Count(i => i.Severity == Severity.High),
            Medium   = all.Count(i => i.Severity == Severity.Medium),
            Low      = all.Count(i => i.Severity == Severity.Low),
            ByType   = all.GroupBy(i => i.IncidentType)
                          .ToDictionary(g => g.Key, g => g.Count())
        };
    }

    public async Task<NearMissSummaryDto> GetNearMissSummaryAsync(
        Guid? siteId, Guid? assetId, DateOnly? from, DateOnly? to)
    {
        from ??= DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-30));
        to   ??= DateOnly.FromDateTime(DateTime.UtcNow);

        var q = _db.NearMisses.Where(n => n.EventDate >= from && n.EventDate <= to);
        if (siteId.HasValue)  q = q.Where(n => n.SiteId  == siteId.Value);
        if (assetId.HasValue) q = q.Where(n => n.AssetId == assetId.Value);

        var all = await q.ToListAsync();

        // Prior-period count for trend
        var span     = (to.Value.DayNumber - from.Value.DayNumber);
        var priorFrom = from.Value.AddDays(-span);
        var qPrior    = _db.NearMisses.Where(n => n.EventDate >= priorFrom && n.EventDate < from);
        if (siteId.HasValue)  qPrior = qPrior.Where(n => n.SiteId  == siteId.Value);
        var priorCount = await qPrior.CountAsync();

        return new NearMissSummaryDto
        {
            Total       = all.Count,
            PriorPeriod = priorCount,
            Critical    = all.Count(n => n.PotentialSeverity == Severity.Critical),
            High        = all.Count(n => n.PotentialSeverity == Severity.High),
            Medium      = all.Count(n => n.PotentialSeverity == Severity.Medium),
            Low         = all.Count(n => n.PotentialSeverity == Severity.Low)
        };
    }

    public async Task<List<RiskHeatmapRow>> GetRiskHeatmapAsync(int periodDays = 30)
    {
        var from = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-periodDays));

        var sites = await _db.Sites.ToListAsync();
        var rows  = new List<RiskHeatmapRow>();

        foreach (var site in sites)
        {
            var incidentCount  = await _db.Incidents.CountAsync(i => i.SiteId == site.SiteId && i.IncidentDate >= from);
            var criticalInc    = await _db.Incidents.CountAsync(i => i.SiteId == site.SiteId && i.IncidentDate >= from && i.Severity == Severity.Critical);
            var highInc        = await _db.Incidents.CountAsync(i => i.SiteId == site.SiteId && i.IncidentDate >= from && i.Severity == Severity.High);
            var nearMissCount  = await _db.NearMisses.CountAsync(n => n.SiteId == site.SiteId && n.EventDate >= from);
            var openCritRisks  = await _db.RiskItems.CountAsync(r => r.SiteId == site.SiteId && r.Status == RiskItemStatus.Open && r.Severity == Severity.Critical);

            // Simple banding: Critical > High > Medium > Low
            var riskBand = RiskBand.Low;
            if (openCritRisks > 0 || criticalInc > 0) riskBand = RiskBand.Critical;
            else if (highInc > 1 || nearMissCount > 3) riskBand = RiskBand.High;
            else if (incidentCount > 0 || nearMissCount > 1) riskBand = RiskBand.Medium;

            rows.Add(new RiskHeatmapRow
            {
                SiteId        = site.SiteId,
                SiteName      = site.SiteName,
                Region        = site.Region,
                IncidentCount = incidentCount,
                NearMissCount = nearMissCount,
                OpenCritRisks = openCritRisks,
                RiskBand      = riskBand
            });
        }

        return rows.OrderByDescending(r => (int)r.RiskBand).ToList();
    }

    public async Task<SiteRiskScoreDto> GetSiteRiskScoreAsync(Guid siteId)
    {
        var from = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-30));

        var incidentSeverityScore = await _db.Incidents
            .Where(i => i.SiteId == siteId && i.IncidentDate >= from)
            .SumAsync(i => (int)i.Severity + 1);  // Low=1 Med=2 High=3 Crit=4

        var nearMissCount   = await _db.NearMisses.CountAsync(n => n.SiteId == siteId && n.EventDate >= from);
        var openRiskCount   = await _db.RiskItems.CountAsync(r  => r.SiteId == siteId && r.Status == RiskItemStatus.Open);

        // Barrier health: percentage of GREEN barriers
        var totalBarriers  = await _db.CriticalBarriers.CountAsync(b => b.SiteId == siteId && b.IsActive);
        var redAmberBarriers = 0;
        if (totalBarriers > 0)
        {
            var barriers = await _db.CriticalBarriers
                .Include(b => b.HealthObservations)
                .Where(b => b.SiteId == siteId && b.IsActive)
                .ToListAsync();

            redAmberBarriers = barriers.Count(b =>
            {
                var latest = b.HealthObservations.OrderBy(o => o.ObservedAt).LastOrDefault();
                return latest != null && latest.RagStatus != D4HSE.Core.Enums.RagStatus.Green;
            });
        }

        // Normalise to 0–100 score (higher = more risk)
        double incNorm      = Math.Min(incidentSeverityScore / 20.0, 1.0) * 100;
        double nearMissNorm = Math.Min(nearMissCount / 10.0, 1.0) * 100;
        double riskNorm     = Math.Min(openRiskCount / 5.0, 1.0) * 100;
        double barrierNorm  = totalBarriers > 0 ? (double)redAmberBarriers / totalBarriers * 100 : 0;

        double score = (incNorm * 0.30) + (nearMissNorm * 0.25) + (riskNorm * 0.25) + (barrierNorm * 0.20);

        var hasQuality = await _db.Incidents
            .AnyAsync(i => i.SiteId == siteId && i.DataQualityStatus != DataQualityStatus.Valid);

        return new SiteRiskScoreDto
        {
            SiteId              = siteId,
            Score               = Math.Round(score, 1),
            IncidentContribution   = Math.Round(incNorm * 0.30, 1),
            NearMissContribution   = Math.Round(nearMissNorm * 0.25, 1),
            OpenRiskContribution   = Math.Round(riskNorm * 0.25, 1),
            BarrierHealthContribution = Math.Round(barrierNorm * 0.20, 1),
            IsPartial           = hasQuality
        };
    }
}

// ── DTOs ────────────────────────────────────────────────────────────────────

public class IncidentSummaryDto
{
    public int Total { get; set; }
    public int Critical { get; set; }
    public int High { get; set; }
    public int Medium { get; set; }
    public int Low { get; set; }
    public Dictionary<string, int> ByType { get; set; } = new();
}

public class NearMissSummaryDto
{
    public int Total { get; set; }
    public int PriorPeriod { get; set; }
    public int Critical { get; set; }
    public int High { get; set; }
    public int Medium { get; set; }
    public int Low { get; set; }
}

public class RiskHeatmapRow
{
    public Guid SiteId { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public int IncidentCount { get; set; }
    public int NearMissCount { get; set; }
    public int OpenCritRisks { get; set; }
    public RiskBand RiskBand { get; set; }
}

public class SiteRiskScoreDto
{
    public Guid SiteId { get; set; }
    public double Score { get; set; }
    public double IncidentContribution { get; set; }
    public double NearMissContribution { get; set; }
    public double OpenRiskContribution { get; set; }
    public double BarrierHealthContribution { get; set; }
    public bool IsPartial { get; set; }
}

public enum RiskBand { Low = 0, Medium = 1, High = 2, Critical = 3 }
