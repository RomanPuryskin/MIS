namespace MedInfoSystem.Core.MedicalRecords;

public sealed class MedicalRecordContent
{
    public string Complaints { get; set; } = string.Empty;

    public string Anamnesis { get; set; } = string.Empty;

    public string ObjectiveStatus { get; set; } = string.Empty;

    public string Diagnosis { get; set; } = string.Empty;

    public string Prescriptions { get; set; } = string.Empty;

    public string Recommendations { get; set; } = string.Empty;

    public string Conclusion { get; set; } = string.Empty;

    public MedicalRecordContent Clone()
    {
        return new MedicalRecordContent
        {
            Complaints = Complaints,
            Anamnesis = Anamnesis,
            ObjectiveStatus = ObjectiveStatus,
            Diagnosis = Diagnosis,
            Prescriptions = Prescriptions,
            Recommendations = Recommendations,
            Conclusion = Conclusion
        };
    }
}
