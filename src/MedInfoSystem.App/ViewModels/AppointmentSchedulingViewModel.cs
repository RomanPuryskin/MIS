using System.Collections.ObjectModel;
using MedInfoSystem.App.Infrastructure;
using MedInfoSystem.App.Models;
using MedInfoSystem.App.Services;

namespace MedInfoSystem.App.ViewModels;

public sealed class AppointmentSchedulingViewModel : WorkspaceViewModelBase
{
    private AppointmentSlot? _selectedSlot;
    private string _confirmationText = "Выберите свободный слот для записи.";
    private string _selectedSpecialty = "Терапевт";
    private string _selectedDoctor = "Орлова Н. В.";
    private DateTime _selectedDate = DateTime.Today;

    public AppointmentSchedulingViewModel(UserSession currentUser, Action<string> navigateTo)
        : base(currentUser, navigateTo)
    {
        Specialties = new ObservableCollection<string> { "Терапевт", "Кардиолог", "Невролог", "Эндокринолог" };
        Doctors = new ObservableCollection<string> { "Орлова Н. В.", "Зайцев Д. М.", "Беляева М. С." };
        Slots = MockMedicalData.GetScheduleSlots();
        ConfirmAppointmentCommand = new RelayCommand(_ => ConfirmAppointment(), _ => SelectedSlot?.Status == "Свободен");
        OpenPatientCardCommand = new RelayCommand(_ => NavigateTo("patient-card"));
    }

    public ObservableCollection<string> Specialties { get; }

    public ObservableCollection<string> Doctors { get; }

    public ObservableCollection<AppointmentSlot> Slots { get; }

    public string SelectedSpecialty
    {
        get => _selectedSpecialty;
        set => SetProperty(ref _selectedSpecialty, value);
    }

    public string SelectedDoctor
    {
        get => _selectedDoctor;
        set => SetProperty(ref _selectedDoctor, value);
    }

    public DateTime SelectedDate
    {
        get => _selectedDate;
        set => SetProperty(ref _selectedDate, value);
    }

    public AppointmentSlot? SelectedSlot
    {
        get => _selectedSlot;
        set
        {
            if (SetProperty(ref _selectedSlot, value))
            {
                ConfirmAppointmentCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string ConfirmationText
    {
        get => _confirmationText;
        set => SetProperty(ref _confirmationText, value);
    }

    public RelayCommand ConfirmAppointmentCommand { get; }

    public RelayCommand OpenPatientCardCommand { get; }

    private void ConfirmAppointment()
    {
        if (SelectedSlot is null)
        {
            return;
        }

        SelectedSlot.Status = "Записан";
        ConfirmationText = $"Запись создана: {SelectedSlot.TimeRange}, {SelectedSlot.DoctorName}, каб. {SelectedSlot.Cabinet}.";
        ConfirmAppointmentCommand.RaiseCanExecuteChanged();
    }
}
