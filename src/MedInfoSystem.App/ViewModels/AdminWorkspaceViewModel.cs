using System.Collections.ObjectModel;
using MedInfoSystem.App.Infrastructure;
using MedInfoSystem.App.Models;
using MedInfoSystem.App.Services;

namespace MedInfoSystem.App.ViewModels;

public sealed class AdminWorkspaceViewModel : WorkspaceViewModelBase
{
    public AdminWorkspaceViewModel(UserSession currentUser, Action<string> navigateTo)
        : base(currentUser, navigateTo)
    {
        Users = MockMedicalData.GetUsers();
        AuditEvents = MockMedicalData.GetAuditEvents();
        DictionaryStats = MockMedicalData.GetDictionaryStats();
        OpenSchedulingCommand = new RelayCommand(_ => NavigateTo("appointments"));
    }

    public ObservableCollection<UserAccount> Users { get; }

    public ObservableCollection<AuditEvent> AuditEvents { get; }

    public ObservableCollection<DictionaryStat> DictionaryStats { get; }

    public RelayCommand OpenSchedulingCommand { get; }
}
