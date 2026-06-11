namespace MedInfoSystem.Core.Scheduling;

public sealed class Schedule
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid DoctorId { get; set; }

    public Guid RoomId { get; set; }

    public DateOnly Date { get; set; }

    public TimeOnly WorkStartsAt { get; set; }

    public TimeOnly WorkEndsAt { get; set; }

    public int DefaultSlotDurationMinutes { get; set; }

    public List<ScheduleSlot> Slots { get; set; } = new();

    public List<ScheduleBreak> Breaks { get; set; } = new();

    public Guid CreatedByUserId { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class ScheduleBreak
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ScheduleId { get; set; }

    public DateTimeOffset StartsAt { get; set; }

    public DateTimeOffset EndsAt { get; set; }

    public string Reason { get; set; } = string.Empty;
}
