using D4HSE.Core.Enums;

namespace D4HSE.Core.Entities;

public class Incident
{
    public Guid IncidentId { get; set; }
    public Guid SiteId { get; set; }
    public Guid? AssetId { get; set; }
    public DateOnly IncidentDate { get; set; }
    public Severity Severity { get; set; }
    public string IncidentType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SourceCategory { get; set; } = "incidents";
    public DataQualityStatus DataQualityStatus { get; set; } = DataQualityStatus.Valid;
    public DateTime IngestedAt { get; set; }

    // Navigation
    public Site Site { get; set; } = null!;
    public Asset? Asset { get; set; }
}
