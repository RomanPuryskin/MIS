using MedInfoSystem.Core.Common;
using MedInfoSystem.Core.Scheduling;
using MedInfoSystem.Infrastructure.PostgreSql;
using Npgsql;

namespace MedInfoSystem.Infrastructure.Scheduling;

public sealed class PostgresAppointmentRepository
{
    private readonly IPostgresConnectionFactory _connectionFactory;

    public PostgresAppointmentRepository(IPostgresConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<Appointment> BookAsync(
        BookAppointmentRequest request,
        OperationContext context,
        CancellationToken cancellationToken = default)
    {
        ValidateBookingRequest(request);

        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await PostgresSession.SetAuditContextAsync(connection, transaction, context, cancellationToken);

        await using (var lockCommand = connection.CreateCommand())
        {
            lockCommand.Transaction = transaction;
            lockCommand.CommandText = """
                update mis.schedule_slots
                set status_code = 'booked'
                where schedule_slot_id = @schedule_slot_id
                  and status_code = 'free'
                """;
            lockCommand.Parameters.AddWithValue("schedule_slot_id", request.ScheduleSlotId);

            var affected = await lockCommand.ExecuteNonQueryAsync(cancellationToken);
            if (affected == 0)
            {
                throw new InvalidOperationException("Selected schedule slot is not free.");
            }
        }

        try
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
                insert into mis.appointments (
                    patient_id,
                    doctor_id,
                    specialty_id,
                    office_id,
                    schedule_slot_id,
                    status_code,
                    source_code,
                    starts_at,
                    ends_at,
                    registrar_comment,
                    created_by_user_id
                )
                values (
                    @patient_id,
                    @doctor_id,
                    @specialty_id,
                    @office_id,
                    @schedule_slot_id,
                    'scheduled',
                    @source_code,
                    @starts_at,
                    @ends_at,
                    @registrar_comment,
                    @created_by_user_id
                )
                returning appointment_id, created_at
                """;

            command.Parameters.AddWithValue("patient_id", request.PatientId);
            command.Parameters.AddWithValue("doctor_id", request.DoctorId);
            command.Parameters.AddWithValue("specialty_id", request.SpecialtyId);
            command.Parameters.AddWithValue("office_id", request.RoomId);
            command.Parameters.AddWithValue("schedule_slot_id", request.ScheduleSlotId);
            command.Parameters.AddWithValue("source_code", ToDbSource(request.Source));
            command.Parameters.AddWithValue("starts_at", request.StartsAt.UtcDateTime);
            command.Parameters.AddWithValue("ends_at", request.EndsAt.UtcDateTime);
            command.Parameters.AddWithValue("registrar_comment", (object?)request.RegistrarComment ?? DBNull.Value);
            command.Parameters.AddWithValue("created_by_user_id", context.ActorUserId);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                throw new InvalidOperationException("PostgreSQL did not return the created appointment.");
            }

            var appointment = new Appointment
            {
                Id = reader.GetGuid(0),
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                SpecialtyId = request.SpecialtyId,
                RoomId = request.RoomId,
                ScheduleSlotId = request.ScheduleSlotId,
                StartsAt = request.StartsAt,
                EndsAt = request.EndsAt,
                Status = AppointmentStatus.Scheduled,
                Source = request.Source,
                RegistrarComment = request.RegistrarComment,
                CreatedByUserId = context.ActorUserId,
                CreatedAt = ReadDateTimeOffset(reader, 1)
            };

            await transaction.CommitAsync(cancellationToken);
            return appointment;
        }
        catch (PostgresException exception) when (exception.SqlState is "23505" or "23P01")
        {
            throw new InvalidOperationException("Appointment conflicts with an existing booking.", exception);
        }
    }

    private static void ValidateBookingRequest(BookAppointmentRequest request)
    {
        if (request.PatientId == Guid.Empty ||
            request.DoctorId == Guid.Empty ||
            request.SpecialtyId == Guid.Empty ||
            request.RoomId == Guid.Empty ||
            request.ScheduleSlotId == Guid.Empty)
        {
            throw new ArgumentException("Patient, doctor, specialty, room and schedule slot are required.", nameof(request));
        }

        if (request.StartsAt >= request.EndsAt)
        {
            throw new ArgumentException("Appointment start time must be earlier than end time.", nameof(request));
        }
    }

    private static string ToDbSource(AppointmentSource source)
    {
        return source switch
        {
            AppointmentSource.Phone => "phone",
            AppointmentSource.Web => "online",
            AppointmentSource.Other => "walk_in",
            _ => "registrar"
        };
    }

    private static DateTimeOffset ReadDateTimeOffset(NpgsqlDataReader reader, int ordinal)
    {
        var value = reader.GetFieldValue<DateTime>(ordinal);
        return new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Utc));
    }
}
