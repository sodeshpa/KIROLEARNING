namespace D4HSE.Core.Entities;

public class Site
{
    public Guid SiteId { get; set; }
    public string SiteName { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    // Navigation
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
    public ICollection<CriticalBarrier> Barriers { get; set; } = new List<CriticalBarrier>();
    public ICollection<Incident> Incidents { get; set; } = new List<Incident>();
    public ICollection<NearMiss> NearMisses { get; set; } = new List<NearMiss>();
    public ICollection<RiskItem> RiskItems { get; set; } = new List<RiskItem>();
    public ICollection<ComplianceRecord> ComplianceRecords { get; set; } = new List<ComplianceRecord>();
}
