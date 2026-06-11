using MedInfoSystem.Core.Common;

namespace MedInfoSystem.Core.Users;

public sealed class SystemUser
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Login { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string PasswordHashAlgorithm { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string? EmployeeNumber { get; set; }

    public string? Email { get; set; }

    public UserStatus Status { get; set; } = UserStatus.Active;

    public List<Role> Roles { get; set; } = new();

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? LastLoginAt { get; set; }

    public DateTimeOffset? PasswordChangedAt { get; set; }

    public bool MustChangePassword { get; set; }

    public int FailedLoginCount { get; set; }

    public bool CanLogin()
    {
        return Status == UserStatus.Active;
    }

    public bool HasPermission(Permission permission)
    {
        return CanLogin() && Roles.Any(role => role.HasPermission(permission));
    }

    public void AssignRole(Role role)
    {
        if (!role.IsActive)
        {
            throw new DomainValidationException("Inactive role cannot be assigned.");
        }

        if (Roles.All(existing => existing.Id != role.Id))
        {
            Roles.Add(role);
        }
    }

    public void RemoveRole(Guid roleId)
    {
        Roles.RemoveAll(role => role.Id == roleId);
    }

    public void Block()
    {
        Status = UserStatus.Blocked;
    }

    public void Unblock()
    {
        Status = UserStatus.Active;
        FailedLoginCount = 0;
    }
}
