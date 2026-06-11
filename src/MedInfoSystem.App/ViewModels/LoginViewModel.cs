using System.Collections.ObjectModel;
using MedInfoSystem.App.Infrastructure;
using MedInfoSystem.App.Models;

namespace MedInfoSystem.App.ViewModels;

public sealed class LoginViewModel : ObservableObject
{
    private readonly Action<UserSession> _onLogin;
    private string _login = "registrar01";
    private RoleOption _selectedRoleOption;

    public LoginViewModel(Action<UserSession> onLogin)
    {
        _onLogin = onLogin;
        RoleOptions = new ObservableCollection<RoleOption>
        {
            new(UserRole.Registrar, UserRole.Registrar.ToDisplayName()),
            new(UserRole.Doctor, UserRole.Doctor.ToDisplayName()),
            new(UserRole.Administrator, UserRole.Administrator.ToDisplayName())
        };

        _selectedRoleOption = RoleOptions[0];
        LoginCommand = new RelayCommand(_ => SignIn());
    }

    public ObservableCollection<RoleOption> RoleOptions { get; }

    public string Login
    {
        get => _login;
        set => SetProperty(ref _login, value);
    }

    public RoleOption SelectedRoleOption
    {
        get => _selectedRoleOption;
        set => SetProperty(ref _selectedRoleOption, value);
    }

    public RelayCommand LoginCommand { get; }

    private void SignIn()
    {
        var displayName = string.IsNullOrWhiteSpace(Login)
            ? SelectedRoleOption.DisplayName
            : Login.Trim();

        _onLogin(new UserSession(displayName, SelectedRoleOption.Role, DateTime.Now));
    }
}
