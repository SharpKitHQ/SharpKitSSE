using System.Windows;

namespace SharpKit;

public partial class Splash : Window
{
    public Splash()
    {
        InitializeComponent();

        var version = GetType().Assembly.GetName().Version;
<<<<<<< HEAD
        VersionString.Text = version is null ? "v(unknown)" : $"{version.Major}.{version.Minor}.{version.Build}";
=======
        VersionString.Text = version is null ? "v(unknown)" : $"v{version.Major}.{version.Minor}.{version.Build}";
>>>>>>> c23067c (armor item editor and other stuff)
    }
}