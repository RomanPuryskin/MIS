namespace MedInfoSystem.Core.Attachments;

public enum AttachmentOwnerType
{
    Patient = 1,
    MedicalRecord = 2
}

public sealed class FileAttachment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public AttachmentOwnerType OwnerType { get; set; }

    public Guid OwnerId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    public string StorageKey { get; set; } = string.Empty;

    public Guid UploadedByUserId { get; set; }

    public DateTimeOffset UploadedAt { get; set; } = DateTimeOffset.UtcNow;
}
