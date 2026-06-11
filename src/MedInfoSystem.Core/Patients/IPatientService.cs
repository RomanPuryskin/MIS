using MedInfoSystem.Core.Attachments;
using MedInfoSystem.Core.Common;

namespace MedInfoSystem.Core.Patients;

public interface IPatientService
{
    Task<PagedResult<Patient>> SearchAsync(
        PatientSearchCriteria criteria,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<DuplicatePatientCandidate>> FindPossibleDuplicatesAsync(
        CreatePatientRequest request,
        CancellationToken cancellationToken = default);

    Task<Patient> CreateAsync(
        CreatePatientRequest request,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        UpdatePatientRequest request,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task ArchiveAsync(
        Guid patientId,
        string reason,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task AddDocumentAsync(
        Guid patientId,
        PatientDocument document,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task AttachFileAsync(
        Guid patientId,
        FileAttachment attachment,
        OperationContext context,
        CancellationToken cancellationToken = default);
}

public sealed class CreatePatientRequest
{
    public string LastName { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string? MiddleName { get; set; }

    public DateOnly BirthDate { get; set; }

    public Gender Gender { get; set; }

    public string Phone { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Address { get; set; }

    public IReadOnlyCollection<PatientDocument> Documents { get; set; } = Array.Empty<PatientDocument>();
}

public sealed class UpdatePatientRequest
{
    public Guid PatientId { get; set; }

    public string LastName { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string? MiddleName { get; set; }

    public DateOnly BirthDate { get; set; }

    public Gender Gender { get; set; }

    public string Phone { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Address { get; set; }
}
