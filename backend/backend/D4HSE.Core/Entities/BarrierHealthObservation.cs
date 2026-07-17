using D4HSE.Core.Enums;

namespace D4HSE.Core.Entities;

public class BarrierHealthObservation
{
    public Guid ObservationId { get; set; }
    public Guid BarrierId { get; set; }
    public DateOnly ObservedAt { get; set; }
    public RagStatus RagStatus { get; set; }
    public decimal? ConditionScore { get; set; }
    public string? Notes { get; set; }
    public string SourceCategory { get; set; } = string.Empty;
    public DataQualityStatus DataQualityStatus { get; set; } = DataQualityStatus.Valid;
    public DateTime IngestedAt { get; set; }

    // Navigation
    public CriticalBarrier Barrier { get; set; } = null!;
}
