using System;

namespace MedInfoSystem.Core.Security;

public enum MedicalRecordStatus
{
    Draft = 1,
    Completed = 2,
    Corrected = 3,
    Annulled = 4
}

public enum MedicalRecordEditAction
{
    UpdateDraft = 1,
    CompleteDraft = 2,
    CreateCorrection = 3,
    AnnulCompleted = 4
}

public static class MedicalRecordEditPolicy
{
    public static bool CanApply(
        MedicalRecordEditAction action,
        MedicalRecordStatus status,
        bool isAuthor,
        bool isSameDepartment,
        Func<SecurityPermission, bool> hasPermission)
    {
        if (status == MedicalRecordStatus.Annulled)
        {
            return false;
        }

        return action switch
        {
            MedicalRecordEditAction.UpdateDraft =>
                status == MedicalRecordStatus.Draft
                && isAuthor
                && hasPermission(SecurityPermission.MedicalRecordUpdateOwnDraft),

            MedicalRecordEditAction.CompleteDraft =>
                status == MedicalRecordStatus.Draft
                && isAuthor
                && hasPermission(SecurityPermission.MedicalRecordCompleteOwn),

            MedicalRecordEditAction.CreateCorrection =>
                status is MedicalRecordStatus.Completed or MedicalRecordStatus.Corrected
                && (
                    isAuthor && hasPermission(SecurityPermission.MedicalRecordCorrectOwnCompleted)
                    || isSameDepartment && hasPermission(SecurityPermission.MedicalRecordCorrectDepartmentCompleted)
                ),

            MedicalRecordEditAction.AnnulCompleted =>
                status is MedicalRecordStatus.Completed or MedicalRecordStatus.Corrected
                && hasPermission(SecurityPermission.MedicalRecordAnnulCompleted),

            _ => false
        };
    }
}
