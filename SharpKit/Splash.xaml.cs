using System.Windows;

namespace SharpKit;

public partial class Splash : Window
{
    public Splash()
    {
        InitializeComponent();

        var version = GetType().Assembly.GetName().Version;
        
        VersionString.Text = version is null ? "v(unknown)" : $"{version.Major}.{version.Minor}.{version.Build}";
    }
}