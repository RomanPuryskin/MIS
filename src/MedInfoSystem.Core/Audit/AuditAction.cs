namespace MedInfoSystem.Core.Audit;

public enum AuditAction
{
    SignIn = 1,
    SignOut = 2,
    CreateUser = 10,
    UpdateUser = 11,
    BlockUser = 12,
    UnblockUser = 13,
    AssignRole = 14,
    CreatePatient = 20,
    UpdatePatient = 21,
    ArchivePatient = 22,
    CreateAppointment = 30,
    RescheduleAppointment = 31,
    CancelAppointment = 32,
    MarkPatientArrived = 33,
    StartAppointment = 34,
    CompleteAppointment = 35,
    MarkNoShow = 36,
    CreateSchedule = 40,
    UpdateSchedule = 41,
    BlockScheduleSlot = 42,
    CreateMedicalRecord = 50,
    UpdateMedicalRecordDraft = 51,
    CompleteMedicalRecord = 52,
    CorrectMedicalRecord = 53,
    AnnulMedicalRecord = 54,
    UpdateDictionary = 70
}
