using System.Collections.ObjectModel;
using MedInfoSystem.App.Infrastructure;
using MedInfoSystem.App.Models;
using MedInfoSystem.App.Services;

namespace MedInfoSystem.App.ViewModels;

public sealed class MedicalRecordEditorViewModel : WorkspaceViewModelBase
{
    private bool _isFinalized;
    private string _recordStatus = "Черновик";
    private string _statusMessage = "Изменения еще не сохранены.";
    private string _selectedTemplate = "Первичный прием";

    public MedicalRecordEditorViewModel(UserSession currentUser, Action<string> navigateTo)
        : base(currentUser, navigateTo)
    {
        Sections = MockMedicalData.GetMedicalRecordSections();
        TemplateOptions = new ObservableCollection<string> { "Первичный прием", "Повторный прием", "Профилактический осмотр" };
        SaveDraftCommand = new RelayCommand(_ => SaveDraft(), _ => !IsFinalized);
        CompleteVisitCommand = new RelayCommand(_ => CompleteVisit(), _ => !IsFinalized);
        OpenPatientCardCommand = new RelayCommand(_ => NavigateTo("patient-card"));
        ApplyTemplateCommand = new RelayCommand(_ => ApplyTemplate(), _ => !IsFinalized);
    }

    public ObservableCollection<MedicalRecordSection> Sections { get; }

    public ObservableCollection<string> TemplateOptions { get; }

    public string SelectedTemplate
    {
        get => _selectedTemplate;
        set => SetProperty(ref _selectedTemplate, value);
    }

    public bool IsFinalized
    {
        get => _isFinalized;
        private set
        {
            if (SetProperty(ref _isFinalized, value))
            {
                SaveDraftCommand.RaiseCanExecuteChanged();
                CompleteVisitCommand.RaiseCanExecuteChanged();
                ApplyTemplateCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string RecordStatus
    {
        get => _recordStatus;
        private set => SetProperty(ref _recordStatus, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public RelayCommand SaveDraftCommand { get; }

    public RelayCommand CompleteVisitCommand { get; }

    public RelayCommand OpenPatientCardCommand { get; }

    public RelayCommand ApplyTemplateCommand { get; }

    private void SaveDraft()
    {
        RecordStatus = "Черновик";
        StatusMessage = $"Черновик сохранен {DateTime.Now:HH:mm}.";
    }

    private void CompleteVisit()
    {
        IsFinalized = true;
        RecordStatus = "Завершена";
        StatusMessage = $"Запись завершена {DateTime.Now:dd.MM.yyyy HH:mm}. Дальнейшие исправления требуют журналирования.";
    }

    private void ApplyTemplate()
    {
        Sections[0].Text = SelectedTemplate switch
        {
            "Повторный прием" => "Жалобы в динамике, контроль ранее назначенного лечения.",
            "Профилактический осмотр" => "Жалоб на момент осмотра не предъявляет.",
            _ => "Основные жалобы пациента на момент первичного обращения."
        };

        StatusMessage = $"Шаблон применен: {SelectedTemplate}.";
    }
}
