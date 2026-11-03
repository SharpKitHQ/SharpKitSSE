using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SharpKit.Windows;

public partial class MainWindowVM : ObservableObject
{
    [ObservableProperty] public partial string Title { get; set; } = "SharpKit";

    public ICommand OpenDataWindow { get; set; }

    [ObservableProperty] public partial bool SavingEnabled { get; set; } = false;

    [ObservableProperty] public partial bool PluginLoaded { get; set; } = false;
    
    [ObservableProperty] public partial string? OpenedPluginPath { get; set; }

    [ObservableProperty] public partial bool WireframeEnabled { get; set; } = false;
    
}