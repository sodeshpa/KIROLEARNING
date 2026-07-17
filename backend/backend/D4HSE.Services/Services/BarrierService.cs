using D4HSE.Core.Entities;
using D4HSE.Core.Enums;
using D4HSE.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace D4HSE.Services.Services;

public class BarrierService
{
    private readonly HseDbContext _db;

    public BarrierService(HseDbContext db) => _db = db;

    public async Task<List<BarrierSummary>> GetBarriersAsync(Guid? siteId, Guid? assetId)
    {
        var query = _db.CriticalBarriers
            .Include(b => b.Site)
            .Include(b => b.Asset)
            .Include(b => b.HealthObservations)
            .Where(b => b.IsActive);

        if (siteId.HasValue)  query = query.Where(b => b.SiteId == siteId.Value);
        if (assetId.HasValue) query = query.Where(b => b.AssetId == assetId.Value);

        var barriers = await query.OrderBy(b => b.CriticalityRank).ToListAsync();

        return barriers.Select(b =>
        {
            var ordered = b.HealthObservations.OrderBy(o => o.ObservedAt).ToList();
            var latest  = ordered.LastOrDefault();
            var prev    = ordered.Count >= 2 ? ordered[^2] : null;

            TrendDirection trend = TrendDirection.Stable;
            if (latest != null && prev != null)
            {
                if ((int)latest.RagStatus > (int)prev.RagStatus) trend = TrendDirection.Degrading;
                else if ((int)latest.RagStatus < (int)prev.RagStatus) trend = TrendDirection.Improving;
            }

            bool isDegraded = prev != null && latest != null
                              && (int)latest.RagStatus > (int)prev.RagStatus;
            bool hasQualityIssue = ordered.Any(o => o.DataQualityStatus != DataQualityStatus.Valid);

            return new BarrierSummary
            {
                BarrierId       = b.BarrierId,
                BarrierName     = b.BarrierName,
                BarrierType     = b.BarrierType,
                CriticalityRank = b.CriticalityRank,
                SiteId          = b.SiteId,
                SiteName        = b.Site.SiteName,
                AssetId         = b.AssetId,
                AssetName       = b.Asset?.AssetName,
                CurrentStatus   = latest?.RagStatus ?? RagStatus.Green,
                ConditionScore  = latest?.ConditionScore,
                LastAssessedDate= latest?.ObservedAt,
                TrendDirection  = trend,
                IsDegraded      = isDegraded,
                HasQualityIssue = hasQualityIssue,
                LatestNotes     = latest?.Notes
            };
        }).ToList();
    }

    public async Task<List<TrendPoint>> GetBarrierTrendAsync(Guid barrierId, int periodDays = 30)
    {
        var from = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-periodDays));
        return await _db.BarrierHealthObservations
            .Where(o => o.BarrierId == barrierId && o.ObservedAt >= from)
            .OrderBy(o => o.ObservedAt)
            .Select(o => new TrendPoint
            {
                Date           = o.ObservedAt,
                RagStatus      = o.RagStatus,
                ConditionScore = o.ConditionScore,
                Notes          = o.Notes
            })
            .ToListAsync();
    }

    public async Task<List<BarrierSummary>> GetDegradedBarriersAsync(Guid? siteId)
        => (await GetBarriersAsync(siteId, null)).Where(b => b.IsDegraded).ToList();
}

// ── DTOs ────────────────────────────────────────────────────────────────────

public class BarrierSummary
{
    public Guid BarrierId { get; set; }
    public string BarrierName { get; set; } = string.Empty;
    public string BarrierType { get; set; } = string.Empty;
    public int CriticalityRank { get; set; }
    public Guid SiteId { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public Guid? AssetId { get; set; }
    public string? AssetName { get; set; }
    public RagStatus CurrentStatus { get; set; }
    public decimal? ConditionScore { get; set; }
    public DateOnly? LastAssessedDate { get; set; }
    public TrendDirection TrendDirection { get; set; }
    public bool IsDegraded { get; set; }
    public bool HasQualityIssue { get; set; }
    public string? LatestNotes { get; set; }
}

public class TrendPoint
{
    public DateOnly Date { get; set; }
    public RagStatus RagStatus { get; set; }
    public decimal? ConditionScore { get; set; }
    public string? Notes { get; set; }
}

public enum TrendDirection { Improving, Stable, Degrading }
