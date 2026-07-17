using D4HSE.Core.Enums;

namespace D4HSE.Core.Entities;

public class MaintenanceRecord
{
    public Guid MaintenanceId { get; set; }
    public Guid AssetId { get; set; }
    public Guid SiteId { get; set; }
    public DateOnly MaintenanceDate { get; set; }
    public string ActivityType { get; set; } = string.Empty;
    public string Outcome { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string SourceCategory { get; set; } = "maintenance";
    public DataQualityStatus DataQualityStatus { get; set; } = DataQualityStatus.Valid;
    public DateTime IngestedAt { get; set; }

    // Navigation
    public Asset Asset { get; set; } = null!;
    public Site Site { get; set; } = null!;
}
