namespace D4HSE.Core.Entities;

public class DataQualityLog
{
    public Guid LogId { get; set; }
    public string SourceCategory { get; set; } = string.Empty;
    public string SourceRecordRef { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public string IssueDescription { get; set; } = string.Empty;
    public DateTime IngestionTimestamp { get; set; }
}
