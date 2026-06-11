namespace MedInfoSystem.Core.MedicalRecords;

public sealed class MedicalRecordTemplate
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public Guid? SpecialtyId { get; set; }

    public MedicalRecordContent Content { get; set; } = new();

    public bool IsActive { get; set; } = true;

    public Guid CreatedByUserId { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
