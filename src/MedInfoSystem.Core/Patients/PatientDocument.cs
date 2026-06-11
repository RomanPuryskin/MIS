namespace MedInfoSystem.Core.Patients;

public sealed class PatientDocument
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid PatientId { get; set; }

    public string TypeCode { get; set; } = string.Empty;

    public string TypeName { get; set; } = string.Empty;

    public string? Series { get; set; }

    public string Number { get; set; } = string.Empty;

    public string? IssuedBy { get; set; }

    public DateOnly? IssuedAt { get; set; }
}
