using MedInfoSystem.Core.Attachments;
using MedInfoSystem.Core.Common;

namespace MedInfoSystem.Core.MedicalRecords;

public sealed class MedicalRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid PatientId { get; set; }

    public Guid DoctorId { get; set; }

    public Guid AppointmentId { get; set; }

    public MedicalRecordContent Content { get; set; } = new();

    public MedicalRecordStatus Status { get; set; } = MedicalRecordStatus.Draft;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? CompletedAt { get; set; }

    public Guid AuthorUserId { get; set; }

    public DateTimeOffset? CorrectedAt { get; set; }

    public DateTimeOffset? AnnulledAt { get; set; }

    public List<MedicalRecordCorrection> Corrections { get; set; } = new();

    public List<FileAttachment> Attachments { get; set; } = new();

    public void SaveDraft(MedicalRecordContent content)
    {
        EnsureEditableDraft();
        Content = content;
    }

    public void Complete(DateTimeOffset occurredAt)
    {
        EnsureEditableDraft();

        if (string.IsNullOrWhiteSpace(Content.Diagnosis) || string.IsNullOrWhiteSpace(Content.Conclusion))
        {
            throw new DomainValidationException("Diagnosis and conclusion are required to complete medical record.");
        }

        Status = MedicalRecordStatus.Completed;
        CompletedAt = occurredAt;
    }

    public void ApplyCorrection(
        MedicalRecordContent correctedContent,
        Guid correctedByUserId,
        string reason,
        DateTimeOffset occurredAt)
    {
        if (Status is not MedicalRecordStatus.Completed and not MedicalRecordStatus.Corrected)
        {
            throw new DomainValidationException("Only completed medical record can be corrected.");
        }

        var correction = new MedicalRecordCorrection
        {
            MedicalRecordId = Id,
            CorrectedByUserId = correctedByUserId,
            CorrectedAt = occurredAt,
            Reason = reason,
            BeforeSummary = Content.Conclusion,
            AfterSummary = correctedContent.Conclusion
        };

        Content = correctedContent;
        Corrections.Add(correction);
        CorrectedAt = occurredAt;
        Status = MedicalRecordStatus.Corrected;
    }

    public void Annul(Guid annulledByUserId, string reason, DateTimeOffset occurredAt)
    {
        if (Status == MedicalRecordStatus.Draft)
        {
            throw new DomainValidationException("Draft medical record should be deleted by normal draft workflow.");
        }

        if (Status == MedicalRecordStatus.Annulled)
        {
            return;
        }

        Corrections.Add(new MedicalRecordCorrection
        {
            MedicalRecordId = Id,
            CorrectedByUserId = annulledByUserId,
            CorrectedAt = occurredAt,
            Reason = reason,
            BeforeSummary = Content.Conclusion,
            AfterSummary = "Annulled"
        });

        Status = MedicalRecordStatus.Annulled;
        AnnulledAt = occurredAt;
    }

    private void EnsureEditableDraft()
    {
        if (Status != MedicalRecordStatus.Draft)
        {
            throw new DomainValidationException("Only draft medical record can be edited directly.");
        }
    }
}
