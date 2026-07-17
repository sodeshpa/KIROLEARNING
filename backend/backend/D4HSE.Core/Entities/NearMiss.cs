using D4HSE.Core.Enums;

namespace D4HSE.Core.Entities;

public class NearMiss
{
    public Guid NearMissId { get; set; }
    public Guid SiteId { get; set; }
    public Guid? AssetId { get; set; }
    public DateOnly EventDate { get; set; }
    public Severity PotentialSeverity { get; set; }
    public string Description { get; set; } = string.Empty;
    public string SourceCategory { get; set; } = "near-misses";
    public DataQualityStatus DataQualityStatus { get; set; } = DataQualityStatus.Valid;
    public DateTime IngestedAt { get; set; }

    // Navigation
    public Site Site { get; set; } = null!;
    public Asset? Asset { get; set; }
}
