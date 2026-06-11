using System.Collections.ObjectModel;
using MedInfoSystem.App.Infrastructure;
using MedInfoSystem.App.Models;

namespace MedInfoSystem.App.ViewModels;

public sealed class MainWindowViewModel : ObservableObject
{
    private object _currentViewModel;
    private UserSession? _currentUser;
    private bool _isAuthenticated;
    private string _currentSectionTitle = "Вход";
    private string _currentSectionDescription = "Авторизация пользователя";

    public MainWindowViewModel()
    {
        _currentViewModel = new LoginViewModel(HandleLogin);
        NavigationItems = new ObservableCollection<NavigationItem>();
        NavigateCommand = new RelayCommand(parameter => Navigate(parameter as NavigationItem), parameter => parameter is NavigationItem);
        LogoutCommand = new RelayCommand(_ => Logout(), _ => IsAuthenticated);
    }

    public ObservableCollection<NavigationItem> NavigationItems { get; }

    public RelayCommand NavigateCommand { get; }

    public RelayCommand LogoutCommand { get; }

    public object CurrentViewModel
    {
        get => _currentViewModel;
        private set => SetProperty(ref _currentViewModel, value);
    }

    public UserSession? CurrentUser
    {
        get => _currentUser;
        private set
        {
            if (SetProperty(ref _currentUser, value))
            {
                OnPropertyChanged(nameof(CurrentUserSummary));
                OnPropertyChanged(nameof(RoleDisplayName));
            }
        }
    }

    public bool IsAuthenticated
    {
        get => _isAuthenticated;
        private set
        {
            if (SetProperty(ref _isAuthenticated, value))
            {
                LogoutCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string CurrentSectionTitle
    {
        get => _currentSectionTitle;
        private set => SetProperty(ref _currentSectionTitle, value);
    }

    public string CurrentSectionDescription
    {
        get => _currentSectionDescription;
        private set => SetProperty(ref _currentSectionDescription, value);
    }

    public string CurrentUserSummary => CurrentUser is null
        ? string.Empty
        : $"{CurrentUser.DisplayName} - {CurrentUser.Role.ToDisplayName()}";

    public string RoleDisplayName => CurrentUser?.Role.ToDisplayName() ?? string.Empty;

    private void HandleLogin(UserSession session)
    {
        CurrentUser = session;
        IsAuthenticated = true;
        BuildNavigation(session.Role);
        Navigate(NavigationItems.First(item => item.Key == "dashboard"));
    }

    private void Logout()
    {
        CurrentUser = null;
        IsAuthenticated = false;
        NavigationItems.Clear();
        CurrentSectionTitle = "Вход";
        CurrentSectionDescription = "Авторизация пользователя";
        CurrentViewModel = new LoginViewModel(HandleLogin);
    }

    private void BuildNavigation(UserRole role)
    {
        NavigationItems.Clear();

        var candidates = new[]
        {
            new NavigationItem("dashboard", "Обзор", "Сводка смены и быстрые действия.", AllRoles()),
            new NavigationItem("registrar", "Регистратура", "Пациенты, поиск, прибытие и очередь.", Roles(UserRole.Registrar)),
            new NavigationItem("doctor", "Кабинет врача", "Расписание, приемы и пациенты врача.", Roles(UserRole.Doctor)),
            new NavigationItem("admin", "Администрирование", "Пользователи, роли, справочники и аудит.", Roles(UserRole.Administrator)),
            new NavigationItem("patient-card", "Карточка пациента", "Демография, документы, контакты и история.", AllRoles()),
            new NavigationItem("appointments", "Расписание", "Запись на прием и контроль слотов.", Roles(UserRole.Registrar, UserRole.Administrator)),
            new NavigationItem("medical-record", "Медицинская запись", "Черновик приема, диагноз и назначения.", Roles(UserRole.Doctor))
        };

        foreach (var item in candidates.Where(item => item.IsAllowedFor(role)))
        {
            NavigationItems.Add(item);
        }
    }

    private void Navigate(NavigationItem? item)
    {
        if (item is null || CurrentUser is null || !item.IsAllowedFor(CurrentUser.Role))
        {
            return;
        }

        foreach (var navigationItem in NavigationItems)
        {
            navigationItem.IsSelected = navigationItem.Key == item.Key;
        }

        CurrentSectionTitle = item.Title;
        CurrentSectionDescription = item.Description;
        CurrentViewModel = CreateViewModel(item.Key, CurrentUser);
    }

    private object CreateViewModel(string key, UserSession currentUser)
    {
        return key switch
        {
            "dashboard" => new DashboardViewModel(currentUser, NavigateByKey),
            "registrar" => new RegistrarWorkspaceViewModel(currentUser, NavigateByKey),
            "doctor" => new DoctorWorkspaceViewModel(currentUser, NavigateByKey),
            "admin" => new AdminWorkspaceViewModel(currentUser, NavigateByKey),
            "patient-card" => new PatientCardViewModel(currentUser, NavigateByKey),
            "appointments" => new AppointmentSchedulingViewModel(currentUser, NavigateByKey),
            "medical-record" => new MedicalRecordEditorViewModel(currentUser, NavigateByKey),
            _ => new DashboardViewModel(currentUser, NavigateByKey)
        };
    }

    private void NavigateByKey(string key)
    {
        var item = NavigationItems.FirstOrDefault(candidate => candidate.Key == key);
        Navigate(item);
    }

    private static IReadOnlyCollection<UserRole> AllRoles()
    {
        return new[] { UserRole.Registrar, UserRole.Doctor, UserRole.Administrator };
    }

    private static IReadOnlyCollection<UserRole> Roles(params UserRole[] roles)
    {
        return roles;
    }
}
