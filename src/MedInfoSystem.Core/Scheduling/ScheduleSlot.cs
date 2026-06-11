using MedInfoSystem.Core.Common;

namespace MedInfoSystem.Core.Scheduling;

public sealed class ScheduleSlot
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ScheduleId { get; set; }

    public Guid DoctorId { get; set; }

    public Guid RoomId { get; set; }

    public DateTimeOffset StartsAt { get; set; }

    public DateTimeOffset EndsAt { get; set; }

    public ScheduleSlotStatus Status { get; set; } = ScheduleSlotStatus.Free;

    public Guid? AppointmentId { get; set; }

    public string? BlockReason { get; set; }

    public bool IsBookable()
    {
        return Status == ScheduleSlotStatus.Free && AppointmentId is null;
    }

    public void Book(Guid appointmentId)
    {
        if (!IsBookable())
        {
            throw new DomainValidationException("Schedule slot is not available for booking.");
        }

        AppointmentId = appointmentId;
        Status = ScheduleSlotStatus.Booked;
    }

    public void Release()
    {
        AppointmentId = null;
        Status = ScheduleSlotStatus.Free;
        BlockReason = null;
    }

    public void Block(string reason)
    {
        if (Status == ScheduleSlotStatus.Booked)
        {
            throw new DomainValidationException("Booked schedule slot cannot be blocked.");
        }

        AppointmentId = null;
        Status = ScheduleSlotStatus.Blocked;
        BlockReason = reason;
    }
}
