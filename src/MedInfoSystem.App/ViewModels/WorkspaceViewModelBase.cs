using MedInfoSystem.App.Infrastructure;
using MedInfoSystem.App.Models;

namespace MedInfoSystem.App.ViewModels;

public abstract class WorkspaceViewModelBase : ObservableObject
{
    protected WorkspaceViewModelBase(UserSession currentUser, Action<string> navigateTo)
    {
        CurrentUser = currentUser;
        NavigateTo = navigateTo;
    }

    public UserSession CurrentUser { get; }

    protected Action<string> NavigateTo { get; }
}
