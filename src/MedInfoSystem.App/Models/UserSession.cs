namespace MedInfoSystem.App.Models;

public sealed record UserSession(string DisplayName, UserRole Role, DateTime LoginAt);
