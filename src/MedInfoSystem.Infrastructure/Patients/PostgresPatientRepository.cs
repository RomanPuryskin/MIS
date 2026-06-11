using System.Text;
using MedInfoSystem.Core.Common;
using MedInfoSystem.Core.Patients;
using MedInfoSystem.Infrastructure.PostgreSql;
using Npgsql;

namespace MedInfoSystem.Infrastructure.Patients;

public sealed class PostgresPatientRepository
{
    private readonly IPostgresConnectionFactory _connectionFactory;

    public PostgresPatientRepository(IPostgresConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<PagedResult<Patient>> SearchAsync(
        PatientSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var pageNumber = Math.Max(criteria.PageNumber, 1);
        var pageSize = Math.Clamp(criteria.PageSize, 1, 200);
        var offset = (pageNumber - 1) * pageSize;

        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();

        var where = new StringBuilder("where 1 = 1");
        AddFilter(command, where, "p.patient_id = @patient_id", "patient_id", criteria.PatientId);
        AddFilter(command, where, "p.last_name ilike @last_name", "last_name", Like(criteria.LastName));
        AddFilter(command, where, "p.first_name ilike @first_name", "first_name", Like(criteria.FirstName));
        AddFilter(command, where, "p.middle_name ilike @middle_name", "middle_name", Like(criteria.MiddleName));
        AddFilter(command, where, "p.birth_date = @birth_date", "birth_date", criteria.BirthDate);
        AddFilter(command, where, "p.phone ilike @phone", "phone", Like(criteria.Phone));

        if (!criteria.IncludeArchived)
        {
            where.AppendLine(" and p.is_active = true");
        }

        if (!string.IsNullOrWhiteSpace(criteria.DocumentNumber))
        {
            where.AppendLine("""
                and exists (
                    select 1
                    from mis.patient_documents pd
                    where pd.patient_id = p.patient_id
                      and pd.is_active = true
                      and pd.document_number ilike @document_number
                )
                """);
            command.Parameters.AddWithValue("document_number", Like(criteria.DocumentNumber)!);
        }

        command.CommandText = $"""
            select count(*) over() as total_count,
                   p.patient_id,
                   p.last_name,
                   p.first_name,
                   p.middle_name,
                   p.birth_date,
                   p.sex,
                   p.phone,
                   p.email,
                   p.address,
                   p.is_active,
                   p.created_at,
                   p.updated_at
            from mis.patients p
            {where}
            order by p.last_name, p.first_name, p.birth_date
            limit @page_size offset @offset
            """;

        command.Parameters.AddWithValue("page_size", pageSize);
        command.Parameters.AddWithValue("offset", offset);

        var items = new List<Patient>();
        var total = 0;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            total = reader.GetInt32(0);
            items.Add(ReadPatient(reader, startsAt: 1));
        }

        return new PagedResult<Patient>
        {
            Items = items,
            TotalCount = total,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<IReadOnlyCollection<Patient>> FindPossibleDuplicatesAsync(
        CreatePatientRequest request,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            select patient_id,
                   last_name,
                   first_name,
                   middle_name,
                   birth_date,
                   sex,
                   phone,
                   email,
                   address,
                   is_active,
                   created_at,
                   updated_at
            from mis.patients
            where is_active = true
              and (
                    (lower(last_name) = lower(@last_name)
                     and lower(first_name) = lower(@first_name)
                     and birth_date = @birth_date)
                   or (phone is not null and phone <> '' and phone = @phone)
              )
            order by created_at desc
            limit 25
            """;
        command.Parameters.AddWithValue("last_name", request.LastName);
        command.Parameters.AddWithValue("first_name", request.FirstName);
        command.Parameters.AddWithValue("birth_date", request.BirthDate);
        command.Parameters.AddWithValue("phone", request.Phone);

        var result = new List<Patient>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            result.Add(ReadPatient(reader, startsAt: 0));
        }

        return result;
    }

    public async Task<Patient> CreateAsync(
        CreatePatientRequest request,
        OperationContext context,
        CancellationToken cancellationToken = default)
    {
        ValidatePatientRequest(request);

        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await PostgresSession.SetAuditContextAsync(connection, transaction, context, cancellationToken);

        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            insert into mis.patients (
                last_name,
                first_name,
                middle_name,
                birth_date,
                sex,
                phone,
                email,
                address,
                created_by_user_id
            )
            values (
                @last_name,
                @first_name,
                @middle_name,
                @birth_date,
                @sex,
                @phone,
                @email,
                @address,
                @created_by_user_id
            )
            returning patient_id,
                      last_name,
                      first_name,
                      middle_name,
                      birth_date,
                      sex,
                      phone,
                      email,
                      address,
                      is_active,
                      created_at,
                      updated_at
            """;
        command.Parameters.AddWithValue("last_name", request.LastName.Trim());
        command.Parameters.AddWithValue("first_name", request.FirstName.Trim());
        command.Parameters.AddWithValue("middle_name", (object?)request.MiddleName?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("birth_date", request.BirthDate);
        command.Parameters.AddWithValue("sex", ToDbGender(request.Gender));
        command.Parameters.AddWithValue("phone", (object?)request.Phone?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("email", (object?)request.Email?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("address", (object?)request.Address?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("created_by_user_id", context.ActorUserId);

        Patient patient;
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            if (!await reader.ReadAsync(cancellationToken))
            {
                throw new InvalidOperationException("PostgreSQL did not return the created patient.");
            }

            patient = ReadPatient(reader, startsAt: 0);
        }

        foreach (var document in request.Documents)
        {
            await AddDocumentCoreAsync(connection, transaction, patient.Id, document, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return patient;
    }

    public async Task ArchiveAsync(
        Guid patientId,
        string reason,
        OperationContext context,
        CancellationToken cancellationToken = default)
    {
        if (patientId == Guid.Empty)
        {
            throw new ArgumentException("Patient id is required.", nameof(patientId));
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new ArgumentException("Archive reason is required.", nameof(reason));
        }

        await using var connection = await _connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await PostgresSession.SetAuditContextAsync(connection, transaction, context, cancellationToken);

        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            update mis.patients
            set is_active = false,
                archived_at = now()
            where patient_id = @patient_id
              and is_active = true
            """;
        command.Parameters.AddWithValue("patient_id", patientId);

        var affected = await command.ExecuteNonQueryAsync(cancellationToken);
        if (affected == 0)
        {
            throw new InvalidOperationException("Active patient was not found.");
        }

        await transaction.CommitAsync(cancellationToken);
    }

    private static async Task AddDocumentCoreAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        Guid patientId,
        PatientDocument document,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(document.TypeCode) || string.IsNullOrWhiteSpace(document.Number))
        {
            return;
        }

        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            insert into mis.patient_documents (
                patient_id,
                document_type_id,
                document_number,
                issued_by,
                issued_at
            )
            select @patient_id,
                   dt.document_type_id,
                   @document_number,
                   @issued_by,
                   @issued_at
            from mis.document_types dt
            where dt.code = @document_type_code
            """;
        command.Parameters.AddWithValue("patient_id", patientId);
        command.Parameters.AddWithValue("document_type_code", document.TypeCode);
        command.Parameters.AddWithValue("document_number", document.Number.Trim());
        command.Parameters.AddWithValue("issued_by", (object?)document.IssuedBy?.Trim() ?? DBNull.Value);
        command.Parameters.AddWithValue("issued_at", (object?)document.IssuedAt ?? DBNull.Value);

        var affected = await command.ExecuteNonQueryAsync(cancellationToken);
        if (affected == 0)
        {
            throw new InvalidOperationException($"Document type '{document.TypeCode}' was not found.");
        }
    }

    private static void AddFilter(
        NpgsqlCommand command,
        StringBuilder where,
        string sql,
        string parameterName,
        object? value)
    {
        if (value is null)
        {
            return;
        }

        if (value is string text && string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        where.AppendLine($" and {sql}");
        command.Parameters.AddWithValue(parameterName, value);
    }

    private static string? Like(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : $"%{value.Trim()}%";
    }

    private static Patient ReadPatient(NpgsqlDataReader reader, int startsAt)
    {
        return new Patient
        {
            Id = reader.GetGuid(startsAt),
            LastName = reader.GetString(startsAt + 1),
            FirstName = reader.GetString(startsAt + 2),
            MiddleName = reader.IsDBNull(startsAt + 3) ? null : reader.GetString(startsAt + 3),
            BirthDate = reader.GetFieldValue<DateOnly>(startsAt + 4),
            Gender = FromDbGender(reader.GetString(startsAt + 5)),
            Phone = reader.IsDBNull(startsAt + 6) ? string.Empty : reader.GetString(startsAt + 6),
            Email = reader.IsDBNull(startsAt + 7) ? null : reader.GetString(startsAt + 7),
            Address = reader.IsDBNull(startsAt + 8) ? null : reader.GetString(startsAt + 8),
            IsArchived = !reader.GetBoolean(startsAt + 9),
            CreatedAt = ReadDateTimeOffset(reader, startsAt + 10),
            UpdatedAt = ReadDateTimeOffset(reader, startsAt + 11)
        };
    }

    private static DateTimeOffset ReadDateTimeOffset(NpgsqlDataReader reader, int ordinal)
    {
        var value = reader.GetFieldValue<DateTime>(ordinal);
        return new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Utc));
    }

    private static string ToDbGender(Gender gender)
    {
        return gender switch
        {
            Gender.Female => "female",
            Gender.Male => "male",
            _ => "unknown"
        };
    }

    private static Gender FromDbGender(string value)
    {
        return value switch
        {
            "female" => Gender.Female,
            "male" => Gender.Male,
            _ => Gender.Unknown
        };
    }

    private static void ValidatePatientRequest(CreatePatientRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.LastName))
        {
            throw new ArgumentException("Patient last name is required.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.FirstName))
        {
            throw new ArgumentException("Patient first name is required.", nameof(request));
        }

        if (request.BirthDate == default)
        {
            throw new ArgumentException("Patient birth date is required.", nameof(request));
        }
    }
}
