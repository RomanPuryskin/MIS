namespace MedInfoSystem.Core.Users;

public sealed class Role
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public UserRoleKind? Kind { get; set; }

    public bool IsSystem { get; set; }

    public bool IsActive { get; set; } = true;

    public HashSet<Permission> Permissions { get; set; } = new();

    public bool HasPermission(Permission permission)
    {
        return IsActive && Permissions.Contains(permission);
    }

    public void Grant(Permission permission)
    {
        Permissions.Add(permission);
    }

    public void Revoke(Permission permission)
    {
        Permissions.Remove(permission);
    }
}
