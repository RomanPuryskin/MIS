namespace MedInfoSystem.Core.MedicalRecords;

public sealed class MedicalRecordCorrection
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid MedicalRecordId { get; set; }

    public Guid CorrectedByUserId { get; set; }

    public DateTimeOffset CorrectedAt { get; set; } = DateTimeOffset.UtcNow;

    public string Reason { get; set; } = string.Empty;

    public string BeforeSummary { get; set; } = string.Empty;

    public string AfterSummary { get; set; } = string.Empty;
}
