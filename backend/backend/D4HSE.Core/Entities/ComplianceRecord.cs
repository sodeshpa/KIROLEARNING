using D4HSE.Core.Enums;

namespace D4HSE.Core.Entities;

public class ComplianceRecord
{
    public Guid ComplianceId { get; set; }
    public Guid SiteId { get; set; }
    public DateOnly PeriodStart { get; set; }
    public DateOnly PeriodEnd { get; set; }
    public ComplianceStatus Status { get; set; } = ComplianceStatus.Unknown;
    public string? Notes { get; set; }
    public DateTime AssessedAt { get; set; }

    // Navigation
    public Site Site { get; set; } = null!;
}
