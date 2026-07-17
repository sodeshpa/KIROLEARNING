namespace D4HSE.Core.Entities;

public class Asset
{
    public Guid AssetId { get; set; }
    public Guid SiteId { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public string AssetType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Site Site { get; set; } = null!;
    public ICollection<CriticalBarrier> Barriers { get; set; } = new List<CriticalBarrier>();
    public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
}
