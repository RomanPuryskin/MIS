using System.Collections.ObjectModel;
using MedInfoSystem.App.Infrastructure;
using MedInfoSystem.App.Models;
using MedInfoSystem.App.Services;

namespace MedInfoSystem.App.ViewModels;

public sealed class DoctorWorkspaceViewModel : WorkspaceViewModelBase
{
    private AppointmentSlot? _selectedAppointment;

    public DoctorWorkspaceViewModel(UserSession currentUser, Action<string> navigateTo)
        : base(currentUser, navigateTo)
    {
        TodayAppointments = MockMedicalData.GetTodayAppointments();
        SelectedAppointment = TodayAppointments.FirstOrDefault();
        OpenPatientCardCommand = new RelayCommand(_ => NavigateTo("patient-card"));
        StartMedicalRecordCommand = new RelayCommand(_ => NavigateTo("medical-record"), _ => SelectedAppointment is not null);
    }

    public ObservableCollection<AppointmentSlot> TodayAppointments { get; }

    public AppointmentSlot? SelectedAppointment
    {
        get => _selectedAppointment;
        set
        {
            if (SetProperty(ref _selectedAppointment, value))
            {
                StartMedicalRecordCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public RelayCommand OpenPatientCardCommand { get; }

    public RelayCommand StartMedicalRecordCommand { get; }
}
