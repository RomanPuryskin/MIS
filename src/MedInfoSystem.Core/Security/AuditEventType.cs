namespace MedInfoSystem.Core.Security;

public enum AuditEventType
{
    AuthenticationSucceeded = 100,
    AuthenticationFailed = 101,
    Logout = 102,
    SessionTimedOut = 103,
    AccountLocked = 104,
    PasswordChanged = 105,
    PasswordResetRequired = 106,

    UserCreated = 200,
    UserUpdated = 201,
    UserBlocked = 202,
    UserUnblocked = 203,
    RoleAssigned = 204,
    RoleRevoked = 205,

    PatientViewed = 300,
    PatientCreated = 301,
    PatientUpdated = 302,
    PatientDuplicateMerged = 303,
    PatientAttachmentAdded = 304,
    PatientAttachmentViewed = 305,

    AppointmentCreated = 400,
    AppointmentRescheduled = 401,
    AppointmentCancelled = 402,
    AppointmentArrivalMarked = 403,
    AppointmentStatusChanged = 404,

    MedicalRecordViewed = 500,
    MedicalRecordDraftCreated = 501,
    MedicalRecordDraftUpdated = 502,
    MedicalRecordCompleted = 503,
    MedicalRecordCorrectionCreated = 504,
    MedicalRecordAnnulled = 505,
    CompletedMedicalRecordEditRejected = 506,

    AuditViewed = 600,
    AuditExported = 601,
    PermissionDenied = 602,

    DictionaryChanged = 700,
    TemplateChanged = 701,
    SystemSettingsChanged = 702,
    ConnectionSettingsChanged = 703,
    BackupStarted = 704,
    BackupCompleted = 705,
    BackupFailed = 706
}
