namespace MedInfoSystem.Core.Security;

public enum SecurityPermission
{
    PatientView = 100,
    PatientCreate = 101,
    PatientUpdateAdministrativeData = 102,
    PatientMergeDuplicates = 103,
    PatientAttachmentRead = 104,
    PatientAttachmentManage = 105,

    AppointmentView = 200,
    AppointmentCreate = 201,
    AppointmentReschedule = 202,
    AppointmentCancel = 203,
    AppointmentMarkArrival = 204,
    AppointmentUpdateStatus = 205,

    ScheduleView = 300,
    ScheduleManage = 301,

    MedicalRecordViewAdministrativeSummary = 400,
    MedicalRecordViewClinical = 401,
    MedicalRecordCreateDraft = 402,
    MedicalRecordUpdateOwnDraft = 403,
    MedicalRecordCompleteOwn = 404,
    MedicalRecordCorrectOwnCompleted = 405,
    MedicalRecordCorrectDepartmentCompleted = 406,
    MedicalRecordAnnulCompleted = 407,
    MedicalRecordAttachmentManage = 408,
    MedicalRecordPrint = 409,

    UserManage = 500,
    RoleAssign = 501,
    DictionaryManage = 502,
    TemplateManage = 503,
    SystemSettingsManage = 504,
    ConnectionSettingsManage = 505,
    BackupManage = 506,

    AuditRead = 600,
    AuditExport = 601,
    ReportViewOperational = 602,
    ReportViewAdministrative = 603,
    TechnicalDiagnosticsRead = 604
}
