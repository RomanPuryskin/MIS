namespace MedInfoSystem.Core.Staff;

public sealed class Room
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Number { get; set; } = string.Empty;

    public string? Name { get; set; }

    public string? Location { get; set; }

    public bool IsActive { get; set; } = true;
}
