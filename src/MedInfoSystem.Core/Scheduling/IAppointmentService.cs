using MedInfoSystem.Core.Common;

namespace MedInfoSystem.Core.Scheduling;

public interface IAppointmentService
{
    Task<Appointment> BookAsync(
        BookAppointmentRequest request,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task RescheduleAsync(
        RescheduleAppointmentRequest request,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task CancelAsync(
        CancelAppointmentRequest request,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task MarkArrivedAsync(
        Guid appointmentId,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task StartAppointmentAsync(
        Guid appointmentId,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task CompleteAppointmentAsync(
        Guid appointmentId,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task MarkNoShowAsync(
        Guid appointmentId,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Appointment>> GetDoctorDayAsync(
        Guid doctorId,
        DateOnly date,
        CancellationToken cancellationToken = default);
}

public sealed class BookAppointmentRequest
{
    public Guid PatientId { get; set; }

    public Guid DoctorId { get; set; }

    public Guid SpecialtyId { get; set; }

    public Guid RoomId { get; set; }

    public Guid ScheduleSlotId { get; set; }

    public DateTimeOffset StartsAt { get; set; }

    public DateTimeOffset EndsAt { get; set; }

    public AppointmentSource Source { get; set; } = AppointmentSource.Registrar;

    public string? RegistrarComment { get; set; }
}

public sealed class RescheduleAppointmentRequest
{
    public Guid AppointmentId { get; set; }

    public Guid NewScheduleSlotId { get; set; }

    public Guid NewRoomId { get; set; }

    public DateTimeOffset NewStartsAt { get; set; }

    public DateTimeOffset NewEndsAt { get; set; }
}

public sealed class CancelAppointmentRequest
{
    public Guid AppointmentId { get; set; }

    public string Reason { get; set; } = string.Empty;
}
