namespace MedInfoSystem.App.Models;

public enum UserRole
{
    Registrar,
    Doctor,
    Administrator
}

public static class UserRoleExtensions
{
    public static string ToDisplayName(this UserRole role)
    {
        return role switch
        {
            UserRole.Registrar => "Регистратор",
            UserRole.Doctor => "Врач",
            UserRole.Administrator => "Администратор системы",
            _ => role.ToString()
        };
    }
}
