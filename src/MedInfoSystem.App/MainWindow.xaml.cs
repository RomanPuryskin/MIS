using System.Windows;
using MedInfoSystem.App.ViewModels;

namespace MedInfoSystem.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}
