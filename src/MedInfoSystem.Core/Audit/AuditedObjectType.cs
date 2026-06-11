namespace MedInfoSystem.Core.Audit;

public enum AuditedObjectType
{
    User = 1,
    Role = 2,
    Patient = 10,
    Doctor = 20,
    Specialty = 21,
    Room = 22,
    Schedule = 30,
    ScheduleSlot = 31,
    Appointment = 32,
    MedicalRecord = 40,
    MedicalRecordTemplate = 41,
    Attachment = 50,
    Dictionary = 60,
    Session = 70
}
