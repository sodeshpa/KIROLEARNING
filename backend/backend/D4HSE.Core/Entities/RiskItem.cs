using D4HSE.Core.Enums;

namespace D4HSE.Core.Entities;

public class RiskItem
{
    public Guid RiskId { get; set; }
    public Guid SiteId { get; set; }
    public Guid? AssetId { get; set; }
    public Guid? BarrierId { get; set; }
    public string RiskDescription { get; set; } = string.Empty;
    public Severity Severity { get; set; }
    public RiskItemStatus Status { get; set; } = RiskItemStatus.Open;
    public DateOnly IdentifiedAt { get; set; }
    public DateOnly? ResolvedAt { get; set; }

    // Navigation
    public Site Site { get; set; } = null!;
    public Asset? Asset { get; set; }
    public CriticalBarrier? Barrier { get; set; }
}
