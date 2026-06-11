using MedInfoSystem.Core.Common;

namespace MedInfoSystem.Core.Audit;

public interface IAuditLogService
{
    Task AppendAsync(
        AuditEntry entry,
        CancellationToken cancellationToken = default);

    Task<PagedResult<AuditEntry>> SearchAsync(
        AuditQuery query,
        CancellationToken cancellationToken = default);
}

public sealed class AuditQuery
{
    public Guid? ActorUserId { get; set; }

    public AuditAction? Action { get; set; }

    public AuditedObjectType? ObjectType { get; set; }

    public Guid? ObjectId { get; set; }

    public DateTimeOffset? OccurredFrom { get; set; }

    public DateTimeOffset? OccurredTo { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 100;
}
