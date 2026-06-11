namespace MedInfoSystem.Core.Audit;

public sealed class AuditEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid? ActorUserId { get; set; }

    public AuditAction Action { get; set; }

    public AuditedObjectType ObjectType { get; set; }

    public Guid? ObjectId { get; set; }

    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;

    public AuditResult Result { get; set; } = AuditResult.Success;

    public string? Details { get; set; }

    public string? ClientAddress { get; set; }

    public string? Workstation { get; set; }
}
