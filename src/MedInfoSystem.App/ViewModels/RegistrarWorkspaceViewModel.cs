using System.Collections.ObjectModel;
using MedInfoSystem.App.Infrastructure;
using MedInfoSystem.App.Models;
using MedInfoSystem.App.Services;

namespace MedInfoSystem.App.ViewModels;

public sealed class RegistrarWorkspaceViewModel : WorkspaceViewModelBase
{
    private string _searchQuery = string.Empty;

    public RegistrarWorkspaceViewModel(UserSession currentUser, Action<string> navigateTo)
        : base(currentUser, navigateTo)
    {
        Patients = MockMedicalData.GetPatients();
        TodayAppointments = MockMedicalData.GetTodayAppointments();
        OpenPatientCardCommand = new RelayCommand(_ => NavigateTo("patient-card"));
        OpenSchedulingCommand = new RelayCommand(_ => NavigateTo("appointments"));
        MarkArrivedCommand = new RelayCommand(parameter =>
        {
            if (parameter is AppointmentSlot appointment && appointment.Status == "Записан")
            {
                appointment.Status = "Прибыл";
            }
        });
    }

    public string SearchQuery
    {
        get => _searchQuery;
        set => SetProperty(ref _searchQuery, value);
    }

    public ObservableCollection<PatientSummary> Patients { get; }

    public ObservableCollection<AppointmentSlot> TodayAppointments { get; }

    public RelayCommand OpenPatientCardCommand { get; }

    public RelayCommand OpenSchedulingCommand { get; }

    public RelayCommand MarkArrivedCommand { get; }
}
