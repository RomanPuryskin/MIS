using System;
using System.Collections.Generic;
using System.Linq;

namespace MedInfoSystem.Core.Security;

public static class RolePermissionMatrix
{
    private static readonly IReadOnlyDictionary<ApplicationRole, SecurityPermission[]> PermissionsByRole =
        new Dictionary<ApplicationRole, SecurityPermission[]>
        {
            [ApplicationRole.Registrar] =
            new[]
            {
                SecurityPermission.PatientView,
                SecurityPermission.PatientCreate,
                SecurityPermission.PatientUpdateAdministrativeData,
                SecurityPermission.PatientAttachmentRead,
                SecurityPermission.AppointmentView,
                SecurityPermission.AppointmentCreate,
                SecurityPermission.AppointmentReschedule,
                SecurityPermission.AppointmentCancel,
                SecurityPermission.AppointmentMarkArrival,
                SecurityPermission.ScheduleView,
                SecurityPermission.MedicalRecordViewAdministrativeSummary
            },

            [ApplicationRole.SeniorRegistrar] =
            new[]
            {
                SecurityPermission.PatientView,
                SecurityPermission.PatientCreate,
                SecurityPermission.PatientUpdateAdministrativeData,
                SecurityPermission.PatientMergeDuplicates,
                SecurityPermission.PatientAttachmentRead,
                SecurityPermission.AppointmentView,
                SecurityPermission.AppointmentCreate,
                SecurityPermission.AppointmentReschedule,
                SecurityPermission.AppointmentCancel,
                SecurityPermission.AppointmentMarkArrival,
                SecurityPermission.ScheduleView,
                SecurityPermission.MedicalRecordViewAdministrativeSummary,
                SecurityPermission.ReportViewOperational
            },

            [ApplicationRole.Doctor] =
            new[]
            {
                SecurityPermission.PatientView,
                SecurityPermission.PatientAttachmentRead,
                SecurityPermission.AppointmentView,
                SecurityPermission.AppointmentUpdateStatus,
                SecurityPermission.ScheduleView,
                SecurityPermission.MedicalRecordViewClinical,
                SecurityPermission.MedicalRecordCreateDraft,
                SecurityPermission.MedicalRecordUpdateOwnDraft,
                SecurityPermission.MedicalRecordCompleteOwn,
                SecurityPermission.MedicalRecordCorrectOwnCompleted,
                SecurityPermission.MedicalRecordAttachmentManage,
                SecurityPermission.MedicalRecordPrint
            },

            [ApplicationRole.DepartmentHead] =
            new[]
            {
                SecurityPermission.PatientView,
                SecurityPermission.PatientAttachmentRead,
                SecurityPermission.AppointmentView,
                SecurityPermission.AppointmentUpdateStatus,
                SecurityPermission.ScheduleView,
                SecurityPermission.MedicalRecordViewClinical,
                SecurityPermission.MedicalRecordCreateDraft,
                SecurityPermission.MedicalRecordUpdateOwnDraft,
                SecurityPermission.MedicalRecordCompleteOwn,
                SecurityPermission.MedicalRecordCorrectOwnCompleted,
                SecurityPermission.MedicalRecordCorrectDepartmentCompleted,
                SecurityPermission.MedicalRecordAttachmentManage,
                SecurityPermission.MedicalRecordPrint,
                SecurityPermission.ReportViewOperational
            },

            [ApplicationRole.ChiefPhysician] =
            new[]
            {
                SecurityPermission.PatientView,
                SecurityPermission.PatientAttachmentRead,
                SecurityPermission.AppointmentView,
                SecurityPermission.ScheduleView,
                SecurityPermission.MedicalRecordViewClinical,
                SecurityPermission.MedicalRecordCreateDraft,
                SecurityPermission.MedicalRecordUpdateOwnDraft,
                SecurityPermission.MedicalRecordCompleteOwn,
                SecurityPermission.MedicalRecordCorrectOwnCompleted,
                SecurityPermission.MedicalRecordCorrectDepartmentCompleted,
                SecurityPermission.MedicalRecordAnnulCompleted,
                SecurityPermission.MedicalRecordAttachmentManage,
                SecurityPermission.MedicalRecordPrint,
                SecurityPermission.AuditRead,
                SecurityPermission.ReportViewOperational,
                SecurityPermission.ReportViewAdministrative
            },

            [ApplicationRole.SystemAdministrator] =
            new[]
            {
                SecurityPermission.UserManage,
                SecurityPermission.RoleAssign,
                SecurityPermission.DictionaryManage,
                SecurityPermission.TemplateManage,
                SecurityPermission.ScheduleManage,
                SecurityPermission.SystemSettingsManage,
                SecurityPermission.ConnectionSettingsManage,
                SecurityPermission.BackupManage,
                SecurityPermission.AuditRead,
                SecurityPermission.AuditExport,
                SecurityPermission.ReportViewAdministrative,
                SecurityPermission.TechnicalDiagnosticsRead
            },

            [ApplicationRole.Auditor] =
            new[]
            {
                SecurityPermission.AuditRead,
                SecurityPermission.AuditExport,
                SecurityPermission.ReportViewAdministrative
            },

            [ApplicationRole.TechnicalSpecialist] =
            new[]
            {
                SecurityPermission.ConnectionSettingsManage,
                SecurityPermission.BackupManage,
                SecurityPermission.TechnicalDiagnosticsRead
            }
        };

    public static IReadOnlyCollection<SecurityPermission> GetPermissions(ApplicationRole role)
    {
        return PermissionsByRole.TryGetValue(role, out var permissions)
            ? Array.AsReadOnly(permissions)
            : Array.Empty<SecurityPermission>();
    }

    public static bool HasPermission(ApplicationRole role, SecurityPermission permission)
    {
        return PermissionsByRole.TryGetValue(role, out var permissions)
            && permissions.Contains(permission);
    }

    public static bool HasPermission(IEnumerable<ApplicationRole> roles, SecurityPermission permission)
    {
        return roles.Any(role => HasPermission(role, permission));
    }
}
