using D4HSE.Core.Enums;
using D4HSE.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace D4HSE.Services.Services;

public class ExecutiveService
{
    private readonly HseDbContext _db;

    public ExecutiveService(HseDbContext db) => _db = db;

    public async Task<ExecutiveKpisDto> GetKpisAsync()
    {
        var from = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(-1));

        // Barrier health score: % of GREEN barriers across all active barriers
        var allBarriers = await _db.CriticalBarriers
            .Include(b => b.HealthObservations)
            .Where(b => b.IsActive)
            .ToListAsync();

        int total = allBarriers.Count;
        int green = allBarriers.Count(b =>
        {
            var latest = b.HealthObservations.OrderBy(o => o.ObservedAt).LastOrDefault();
            return latest == null || latest.RagStatus == RagStatus.Green;
        });

        double barrierHealthScore = total > 0 ? Math.Round((double)green / total * 100, 1) : 0;

        var openCriticalRisks = await _db.RiskItems
            .CountAsync(r => r.Status == RiskItemStatus.Open && r.Severity == Severity.Critical);

        var incidentsMtd = await _db.Incidents
            .CountAsync(i => i.IncidentDate >= from);

        var compliance = await _db.ComplianceRecords
            .GroupBy(c => c.SiteId)
            .Select(g => g.OrderByDescending(c => c.AssessedAt).First())
            .ToListAsync();

        int compliantSites    = compliance.Count(c => c.Status == ComplianceStatus.Compliant);
        int totalSitesWithRec = compliance.Count;
        double complianceRate = totalSitesWithRec > 0
            ? Math.Round((double)compliantSites / totalSitesWithRec * 100, 1) : 0;

        return new ExecutiveKpisDto
        {
            BarrierHealthScore = barrierHealthScore,
            OpenCriticalRisks  = openCriticalRisks,
            IncidentsMtd       = incidentsMtd,
            ComplianceRate     = complianceRate,
            TotalSites         = await _db.Sites.CountAsync()
        };
    }

    public async Task<List<CriticalRiskDto>> GetOpenCriticalRisksAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return await _db.RiskItems
            .Include(r => r.Site)
            .Where(r => r.Status == RiskItemStatus.Open && r.Severity == Severity.Critical)
            .OrderBy(r => r.IdentifiedAt)
            .Select(r => new CriticalRiskDto
            {
                RiskId          = r.RiskId,
                SiteId          = r.SiteId,
                SiteName        = r.Site.SiteName,
                RiskDescription = r.RiskDescription,
                IdentifiedAt    = r.IdentifiedAt,
                DaysOpen        = today.DayNumber - r.IdentifiedAt.DayNumber
            })
            .ToListAsync();
    }

    public async Task<BarrierHealthScoreDto> GetBarrierHealthScoreAsync()
    {
        var barriers = await _db.CriticalBarriers
            .Include(b => b.HealthObservations)
            .Include(b => b.Site)
            .Where(b => b.IsActive)
            .ToListAsync();

        int total = barriers.Count;
        int green = 0, amber = 0, red = 0;

        foreach (var b in barriers)
        {
            var latest = b.HealthObservations.OrderBy(o => o.ObservedAt).LastOrDefault();
            var status = latest?.RagStatus ?? RagStatus.Green;
            if (status == RagStatus.Green) green++;
            else if (status == RagStatus.Amber) amber++;
            else red++;
        }

        return new BarrierHealthScoreDto
        {
            Total = total,
            Green = green,
            Amber = amber,
            Red   = red,
            Score = total > 0 ? Math.Round((double)green / total * 100, 1) : 0
        };
    }

    public async Task<ComplianceSummaryDto> GetComplianceSummaryAsync()
    {
        var latest = await _db.ComplianceRecords
            .Include(c => c.Site)
            .GroupBy(c => c.SiteId)
            .Select(g => g.OrderByDescending(c => c.AssessedAt).First())
            .ToListAsync();

        return new ComplianceSummaryDto
        {
            Compliant    = latest.Count(c => c.Status == ComplianceStatus.Compliant),
            NonCompliant = latest.Count(c => c.Status == ComplianceStatus.NonCompliant),
            Unknown      = latest.Count(c => c.Status == ComplianceStatus.Unknown),
            Sites        = latest.Select(c => new SiteComplianceItem
            {
                SiteId   = c.SiteId,
                SiteName = c.Site.SiteName,
                Status   = c.Status.ToString(),
                Notes    = c.Notes
            }).ToList()
        };
    }
}

// ── DTOs ─────────────────────────────────────────────────────────────────────

public class ExecutiveKpisDto
{
    public double BarrierHealthScore { get; set; }
    public int OpenCriticalRisks { get; set; }
    public int IncidentsMtd { get; set; }
    public double ComplianceRate { get; set; }
    public int TotalSites { get; set; }
}

public class CriticalRiskDto
{
    public Guid RiskId { get; set; }
    public Guid SiteId { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public string RiskDescription { get; set; } = string.Empty;
    public DateOnly IdentifiedAt { get; set; }
    public int DaysOpen { get; set; }
}

public class BarrierHealthScoreDto
{
    public int Total { get; set; }
    public int Green { get; set; }
    public int Amber { get; set; }
    public int Red { get; set; }
    public double Score { get; set; }
}

public class ComplianceSummaryDto
{
    public int Compliant { get; set; }
    public int NonCompliant { get; set; }
    public int Unknown { get; set; }
    public List<SiteComplianceItem> Sites { get; set; } = new();
}

public class SiteComplianceItem
{
    public Guid SiteId { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
