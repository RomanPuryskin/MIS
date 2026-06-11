using MedInfoSystem.App.Infrastructure;

namespace MedInfoSystem.App.Models;

public sealed record DashboardMetric(string Title, string Value, string Caption, string Accent);

public sealed record DashboardAction(string Key, string Title, string Description);

public sealed class PatientSummary : ObservableObject
{
    public PatientSummary(
        string cardNumber,
        string fullName,
        DateTime birthDate,
        string phone,
        string policyNumber,
        string riskNote)
    {
        CardNumber = cardNumber;
        FullName = fullName;
        BirthDate = birthDate;
        Phone = phone;
        PolicyNumber = policyNumber;
        RiskNote = riskNote;
    }

    public string CardNumber { get; set; }

    public string FullName { get; set; }

    public DateTime BirthDate { get; set; }

    public string Phone { get; set; }

    public string PolicyNumber { get; set; }

    public string RiskNote { get; set; }
}

public sealed class AppointmentSlot : ObservableObject
{
    private string _status;

    public AppointmentSlot(
        DateTime start,
        DateTime end,
        string patientName,
        string patientCardNumber,
        string doctorName,
        string specialty,
        string cabinet,
        string status)
    {
        Start = start;
        End = end;
        PatientName = patientName;
        PatientCardNumber = patientCardNumber;
        DoctorName = doctorName;
        Specialty = specialty;
        Cabinet = cabinet;
        _status = status;
    }

    public DateTime Start { get; }

    public DateTime End { get; }

    public string PatientName { get; }

    public string PatientCardNumber { get; }

    public string DoctorName { get; }

    public string Specialty { get; }

    public string Cabinet { get; }

    public string TimeRange => $"{Start:HH:mm}-{End:HH:mm}";

    public string Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }
}

public sealed class MedicalRecordSection : ObservableObject
{
    private string _text;

    public MedicalRecordSection(string title, string text)
    {
        Title = title;
        _text = text;
    }

    public string Title { get; }

    public string Text
    {
        get => _text;
        set => SetProperty(ref _text, value);
    }
}

public sealed class UserAccount : ObservableObject
{
    private string _status;

    public UserAccount(string login, string fullName, UserRole role, string status, DateTime lastLogin)
    {
        Login = login;
        FullName = fullName;
        Role = role;
        _status = status;
        LastLogin = lastLogin;
    }

    public string Login { get; }

    public string FullName { get; }

    public UserRole Role { get; }

    public string RoleName => Role.ToDisplayName();

    public DateTime LastLogin { get; }

    public string Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }
}

public sealed record AuditEvent(DateTime OccurredAt, string User, string Action, string ObjectName, string Result);

public sealed record DictionaryStat(string Name, string Count, string UpdatedAt);

public sealed record PatientVisit(DateTime Date, string Doctor, string Reason, string Status);

public sealed record PatientDocument(string Type, string Number, string IssuedBy);
