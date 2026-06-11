namespace MedInfoSystem.Core.Staff;

public sealed class Doctor
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid? UserId { get; set; }

    public Guid SpecialtyId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string? PersonnelNumber { get; set; }

    public bool IsActive { get; set; } = true;
}
