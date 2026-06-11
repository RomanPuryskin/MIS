using MedInfoSystem.Core.Attachments;
using MedInfoSystem.Core.Common;

namespace MedInfoSystem.Core.MedicalRecords;

public interface IMedicalRecordService
{
    Task<MedicalRecord> CreateDraftAsync(
        CreateMedicalRecordDraftRequest request,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task SaveDraftAsync(
        SaveMedicalRecordDraftRequest request,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task CompleteAsync(
        Guid medicalRecordId,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task CorrectCompletedAsync(
        CorrectMedicalRecordRequest request,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task AnnulAsync(
        Guid medicalRecordId,
        string reason,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task AttachFileAsync(
        Guid medicalRecordId,
        FileAttachment attachment,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task<MedicalRecord?> GetByAppointmentAsync(
        Guid appointmentId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<MedicalRecord>> GetPatientHistoryAsync(
        Guid patientId,
        CancellationToken cancellationToken = default);

    Task<MedicalRecordContent> ApplyTemplateAsync(
        Guid templateId,
        MedicalRecordContent currentContent,
        CancellationToken cancellationToken = default);
}

public sealed class CreateMedicalRecordDraftRequest
{
    public Guid PatientId { get; set; }

    public Guid DoctorId { get; set; }

    public Guid AppointmentId { get; set; }

    public Guid AuthorUserId { get; set; }
}

public sealed class SaveMedicalRecordDraftRequest
{
    public Guid MedicalRecordId { get; set; }

    public MedicalRecordContent Content { get; set; } = new();
}

public sealed class CorrectMedicalRecordRequest
{
    public Guid MedicalRecordId { get; set; }

    public MedicalRecordContent CorrectedContent { get; set; } = new();

    public string Reason { get; set; } = string.Empty;
}
