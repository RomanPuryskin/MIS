using MedInfoSystem.Core.Common;

namespace MedInfoSystem.Core.Scheduling;

public sealed class Appointment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid PatientId { get; set; }

    public Guid DoctorId { get; set; }

    public Guid SpecialtyId { get; set; }

    public Guid RoomId { get; set; }

    public Guid ScheduleSlotId { get; set; }

    public DateTimeOffset StartsAt { get; set; }

    public DateTimeOffset EndsAt { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

    public AppointmentSource Source { get; set; } = AppointmentSource.Registrar;

    public string? RegistrarComment { get; set; }

    public string? CancellationReason { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Guid CreatedByUserId { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public DateTimeOffset? StatusChangedAt { get; set; }

    public void MarkArrived(DateTimeOffset occurredAt)
    {
        EnsureStatus(AppointmentStatus.Scheduled);
        Status = AppointmentStatus.Arrived;
        StatusChangedAt = occurredAt;
    }

    public void Start(DateTimeOffset occurredAt)
    {
        if (Status is not AppointmentStatus.Arrived and not AppointmentStatus.Scheduled)
        {
            throw new DomainValidationException("Only scheduled or arrived appointment can be started.");
        }

        Status = AppointmentStatus.InProgress;
        StatusChangedAt = occurredAt;
    }

    public void Complete(DateTimeOffset occurredAt)
    {
        EnsureStatus(AppointmentStatus.InProgress);
        Status = AppointmentStatus.Completed;
        StatusChangedAt = occurredAt;
    }

    public void Cancel(string reason, DateTimeOffset occurredAt)
    {
        if (Status is AppointmentStatus.Completed or AppointmentStatus.Cancelled or AppointmentStatus.NoShow)
        {
            throw new DomainValidationException("Appointment cannot be cancelled in its current status.");
        }

        CancellationReason = reason;
        Status = AppointmentStatus.Cancelled;
        StatusChangedAt = occurredAt;
    }

    public void MarkNoShow(DateTimeOffset occurredAt)
    {
        if (Status is not AppointmentStatus.Scheduled and not AppointmentStatus.Arrived)
        {
            throw new DomainValidationException("Only scheduled or arrived appointment can be marked as no-show.");
        }

        Status = AppointmentStatus.NoShow;
        StatusChangedAt = occurredAt;
    }

    public void Reschedule(
        Guid scheduleSlotId,
        Guid roomId,
        DateTimeOffset startsAt,
        DateTimeOffset endsAt,
        DateTimeOffset occurredAt)
    {
        if (Status is not AppointmentStatus.Scheduled and not AppointmentStatus.Arrived)
        {
            throw new DomainValidationException("Appointment cannot be rescheduled in its current status.");
        }

        ScheduleSlotId = scheduleSlotId;
        RoomId = roomId;
        StartsAt = startsAt;
        EndsAt = endsAt;
        UpdatedAt = occurredAt;
    }

    private void EnsureStatus(AppointmentStatus expected)
    {
        if (Status != expected)
        {
            throw new DomainValidationException($"Appointment status must be {expected}.");
        }
    }
}
