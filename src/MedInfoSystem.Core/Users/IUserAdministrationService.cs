using MedInfoSystem.Core.Common;

namespace MedInfoSystem.Core.Users;

public interface IUserAdministrationService
{
    Task<SystemUser> CreateUserAsync(
        CreateUserRequest request,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task UpdateUserAsync(
        UpdateUserRequest request,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task BlockUserAsync(
        Guid userId,
        string reason,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task UnblockUserAsync(
        Guid userId,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task AssignRoleAsync(
        Guid userId,
        Guid roleId,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<Role>> GetRolesAsync(CancellationToken cancellationToken = default);
}

public sealed class CreateUserRequest
{
    public string Login { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? EmployeeNumber { get; set; }

    public string TemporaryPassword { get; set; } = string.Empty;

    public IReadOnlyCollection<Guid> RoleIds { get; set; } = Array.Empty<Guid>();
}

public sealed class UpdateUserRequest
{
    public Guid UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? EmployeeNumber { get; set; }

    public UserStatus Status { get; set; }
}
