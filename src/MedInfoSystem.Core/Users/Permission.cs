namespace MedInfoSystem.Core.Users;

public enum Permission
{
    ViewPatients = 1,
    ManagePatients = 2,
    AttachPatientFiles = 3,
    ViewSchedules = 10,
    ManageSchedules = 11,
    BookAppointments = 12,
    ChangeAppointmentStatus = 13,
    ViewOwnDoctorSchedule = 20,
    ViewMedicalRecords = 21,
    CreateMedicalRecords = 22,
    CompleteMedicalRecords = 23,
    CorrectCompletedMedicalRecords = 24,
    AnnulMedicalRecords = 25,
    AttachMedicalRecordFiles = 26,
    PrintMedicalDocuments = 27,
    ManageUsers = 40,
    ManageRoles = 41,
    ManageDictionaries = 42,
    ViewAuditLog = 50,
    ViewReports = 60,
    ExportReports = 61
}
