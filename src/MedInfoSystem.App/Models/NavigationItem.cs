using MedInfoSystem.App.Infrastructure;

namespace MedInfoSystem.App.Models;

public sealed class NavigationItem : ObservableObject
{
    private bool _isSelected;

    public NavigationItem(string key, string title, string description, IReadOnlyCollection<UserRole> allowedRoles)
    {
        Key = key;
        Title = title;
        Description = description;
        AllowedRoles = allowedRoles;
    }

    public string Key { get; }

    public string Title { get; }

    public string Description { get; }

    public IReadOnlyCollection<UserRole> AllowedRoles { get; }

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }

    public bool IsAllowedFor(UserRole role)
    {
        return AllowedRoles.Contains(role);
    }
}
