using MedInfoSystem.Core.Common;

namespace MedInfoSystem.Core.Users;

public interface IAuthenticationService
{
    Task<AuthenticationResult> AuthenticateAsync(
        string login,
        string password,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task SignOutAsync(
        Guid userId,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task ChangePasswordAsync(
        Guid userId,
        string currentPassword,
        string newPassword,
        OperationContext context,
        CancellationToken cancellationToken = default);

    Task ForcePasswordChangeAsync(
        Guid userId,
        string temporaryPassword,
        OperationContext context,
        CancellationToken cancellationToken = default);
}

public sealed class AuthenticationResult
{
    public bool Succeeded { get; init; }

    public Guid? UserId { get; init; }

    public string? FailureReason { get; init; }

    public bool MustChangePassword { get; init; }
}
