using System.Collections.ObjectModel;
using MedInfoSystem.App.Infrastructure;
using MedInfoSystem.App.Models;
using MedInfoSystem.App.Services;

namespace MedInfoSystem.App.ViewModels;

public sealed class DashboardViewModel : WorkspaceViewModelBase
{
    public DashboardViewModel(UserSession currentUser, Action<string> navigateTo)
        : base(currentUser, navigateTo)
    {
        Metrics = MockMedicalData.GetMetrics(currentUser.Role);
        Actions = MockMedicalData.GetRoleActions(currentUser.Role);
        TodayAppointments = MockMedicalData.GetTodayAppointments();
        OpenActionCommand = new RelayCommand(parameter =>
        {
            if (parameter is DashboardAction action)
            {
                NavigateTo(action.Key);
            }
        });
    }

    public string Title => $"Добрый день, {CurrentUser.DisplayName}";

    public string ShiftCaption => $"Вход выполнен: {CurrentUser.LoginAt:dd.MM.yyyy HH:mm}";

    public ObservableCollection<DashboardMetric> Metrics { get; }

    public ObservableCollection<DashboardAction> Actions { get; }

    public ObservableCollection<AppointmentSlot> TodayAppointments { get; }

    public RelayCommand OpenActionCommand { get; }
}
