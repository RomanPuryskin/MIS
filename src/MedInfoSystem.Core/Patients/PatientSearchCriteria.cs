namespace MedInfoSystem.Core.Patients;

public sealed class PatientSearchCriteria
{
    public string? LastName { get; set; }

    public string? FirstName { get; set; }

    public string? MiddleName { get; set; }

    public DateOnly? BirthDate { get; set; }

    public string? Phone { get; set; }

    public string? DocumentNumber { get; set; }

    public Guid? PatientId { get; set; }

    public bool IncludeArchived { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 50;
}

public sealed class DuplicatePatientCandidate
{
    public Patient Patient { get; init; } = new();

    public string MatchReason { get; init; } = string.Empty;
}
