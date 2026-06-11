using MedInfoSystem.Core.Attachments;

namespace MedInfoSystem.Core.Patients;

public sealed class Patient
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string LastName { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string? MiddleName { get; set; }

    public DateOnly BirthDate { get; set; }

    public Gender Gender { get; set; } = Gender.Unknown;

    public string Phone { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Address { get; set; }

    public List<PatientDocument> Documents { get; set; } = new();

    public List<FileAttachment> Attachments { get; set; } = new();

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public bool IsArchived { get; set; }

    public string FullName
    {
        get
        {
            return string.Join(
                " ",
                new[] { LastName, FirstName, MiddleName }.Where(part => !string.IsNullOrWhiteSpace(part)));
        }
    }
}
