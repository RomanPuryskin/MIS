namespace MedInfoSystem.Core.Common;

public sealed class OperationContext
{
    public Guid ActorUserId { get; set; }

    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;

    public string? ClientAddress { get; set; }

    public string? Workstation { get; set; }

    public string? Reason { get; set; }
}
