using MedInfoSystem.Core.Common;

namespace MedInfoSystem.Core.Scheduling;

public interface IScheduleService
{
    Task<Schedule> CreateScheduleAsync(
        CreateScheduleRequest request,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ScheduleSlot>> GetSlotsAsync(
        ScheduleQuery query,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ScheduleSlot>> GetFreeSlotsAsync(
        ScheduleQuery query,
        CancellationToken cancellationToken = default);

    Task BlockSlotAsync(
        Guid slotId,
        string reason,
        OperationContext context,
        CancellationToken cancellationToken = default);
}

public sealed class CreateScheduleRequest
{
    public Guid DoctorId { get; set; }

    public Guid RoomId { get; set; }

    public DateOnly Date { get; set; }

    public TimeOnly WorkStartsAt { get; set; }

    public TimeOnly WorkEndsAt { get; set; }

    public int SlotDurationMinutes { get; set; }

    public IReadOnlyCollection<ScheduleBreakRequest> Breaks { get; set; } = Array.Empty<ScheduleBreakRequest>();
}

public sealed class ScheduleBreakRequest
{
    public DateTimeOffset StartsAt { get; set; }

    public DateTimeOffset EndsAt { get; set; }

    public string Reason { get; set; } = string.Empty;
}

public sealed class ScheduleQuery
{
    public Guid? DoctorId { get; set; }

    public Guid? SpecialtyId { get; set; }

    public Guid? RoomId { get; set; }

    public DateOnly DateFrom { get; set; }

    public DateOnly DateTo { get; set; }
}
