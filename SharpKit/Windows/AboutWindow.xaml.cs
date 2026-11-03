using System.Windows;
using SharpKit.Generated;

namespace SharpKit.Windows;

public partial class AboutWindow : Window
{
    
    public AboutWindow()
    {
        InitializeComponent();
        AboutText.Text = $"{AboutFile.AboutText}\n\n{AboutFile.ThirdPartyNotices}";
        var version = GetType().Assembly.GetName().Version;
        VersionText.Text = version is null ? "v(unknown)" : $"{version.Major}.{version.Minor}.{version.Build}";
    }
}