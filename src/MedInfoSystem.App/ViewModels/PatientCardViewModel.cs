using System.Collections.ObjectModel;
using MedInfoSystem.App.Infrastructure;
using MedInfoSystem.App.Models;
using MedInfoSystem.App.Services;

namespace MedInfoSystem.App.ViewModels;

public sealed class PatientCardViewModel : WorkspaceViewModelBase
{
    public PatientCardViewModel(UserSession currentUser, Action<string> navigateTo)
        : base(currentUser, navigateTo)
    {
        Patient = MockMedicalData.GetPatients()[0];
        Visits = MockMedicalData.GetPatientVisits();
        Documents = MockMedicalData.GetPatientDocuments();
        OpenSchedulingCommand = new RelayCommand(_ => NavigateTo("appointments"), _ => CanSchedule);
        OpenMedicalRecordCommand = new RelayCommand(_ => NavigateTo("medical-record"), _ => CanCreateMedicalRecord);
    }

    public PatientSummary Patient { get; }

    public ObservableCollection<PatientVisit> Visits { get; }

    public ObservableCollection<PatientDocument> Documents { get; }

    public bool CanEditDemographics => CurrentUser.Role is UserRole.Registrar or UserRole.Administrator;

    public bool CanSchedule => CurrentUser.Role is UserRole.Registrar or UserRole.Administrator;

    public bool CanCreateMedicalRecord => CurrentUser.Role is UserRole.Doctor;

    public string AccessCaption => CurrentUser.Role switch
    {
        UserRole.Registrar => "Доступ: регистрационные данные и ограниченная история посещений.",
        UserRole.Doctor => "Доступ: ЭМК и медицинская история в рамках приема.",
        _ => "Доступ: административный просмотр без правки медицинских записей."
    };

    public RelayCommand OpenSchedulingCommand { get; }

    public RelayCommand OpenMedicalRecordCommand { get; }
}
