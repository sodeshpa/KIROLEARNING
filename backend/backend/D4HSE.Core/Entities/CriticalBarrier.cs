namespace D4HSE.Core.Entities;

public class CriticalBarrier
{
    public Guid BarrierId { get; set; }
    public Guid SiteId { get; set; }
    public Guid? AssetId { get; set; }
    public string BarrierName { get; set; } = string.Empty;
    public string BarrierType { get; set; } = string.Empty;
    public int CriticalityRank { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Site Site { get; set; } = null!;
    public Asset? Asset { get; set; }
    public ICollection<BarrierHealthObservation> HealthObservations { get; set; } = new List<BarrierHealthObservation>();
}
