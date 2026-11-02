using System.IO;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using SharpKit.Data;
using SharpKit.Exceptions;
using SharpKit.Reflection;
using SharpKit.Util;
using SharpKit.Windows;
using SharpKit.Windows.Data;

namespace SharpKit;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly IServiceProvider _sp;
    private readonly ArgContainer _args;
    private readonly MainWindowVM _vm;
    private readonly PluginFileManager _pfm;
    private readonly EditorProvider _edp;
    private readonly WindowPosConfigManager _wpcm;
    
    private readonly CellEditor _cellEditor;

    public MainWindow(IServiceProvider sp, ArgContainer args, MainWindowVM vm, PluginFileManager pfm, EditorProvider edp, WindowPosConfigManager wpcm,
        CellEditor cellEditor)
    {
        _sp = sp;
        _args = args;
        _vm = vm;
        _pfm = pfm;
        _edp = edp;
        _wpcm = wpcm;
        _cellEditor = cellEditor;
        
        InitializeComponent();

        DataContext = _vm;

        pfm.PluginLoaded += filename =>
        {
            _vm.OpenedPluginPath = filename;
            Log.Debug("OpenedPluginPath: {Path}", filename);
            _vm.SavingEnabled = true;
            _vm.PluginLoaded = true;
            _vm.Title = $"SharpKit [{Path.GetFileName(filename)}]";
        };

        pfm.PluginCreated += name =>
        {
            _vm.OpenedPluginPath = Path.Combine(_pfm.GetEnv().DataFolderPath, name);
            _vm.PluginLoaded = true;
            _vm.SavingEnabled = true;
            _vm.Title = $"SharpKit [{name}]";
        };
        
        _vm.OpenDataWindow = new RelayCommand(() =>
        {
            var dialog = _sp.GetRequiredService<DataFileSelectorWindow>();
            if (dialog.ShowDialog() == true)
            {
                var activeFile = _pfm.GetActiveFileName();
                if (activeFile is null) return;
                _vm.Title = $"SharpKit [{activeFile}]";
                OnPluginLoad();
            }
        });
    }

    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);
        
        if (!string.IsNullOrEmpty(_args.LoadPluginName))
        {
            var dialog = _sp.GetRequiredService<DataFileSelectorWindow>();
            if (dialog.LoadByName(_args.LoadPluginName))
            {
                OnPluginLoad();
            }
            else
            {
                Log.Error("Something fucked");
            }
        }
    }

    private void File_Data_OnClick(object sender, RoutedEventArgs e)
    {
        var dialog = _sp.GetRequiredService<DataFileSelectorWindow>();
        if (dialog.ShowDialog() == true)
        {
            var activeFile = _pfm.GetActiveFileName();
            if (activeFile is null) return;
            _vm.Title = $"SharpKit [{activeFile}]";
            OnPluginLoad();
        }
    }

    private void OnPluginLoad()
    {
        var formExplorer = new FormExplorer(_pfm, _edp, _wpcm)
        {
            Owner = this,
            ShowInTaskbar = false
        };
        formExplorer.Show();

        var cellExplorer = _sp.GetRequiredService<CellExplorer>();
        cellExplorer.Owner = this;
        cellExplorer.ShowInTaskbar = false;
        cellExplorer.Show();
        
        _cellEditor.Owner = this;
        _cellEditor.ShowInTaskbar = false;
        _cellEditor.Show();
        
        formExplorer.Left = ((Width / 3) * 2) - 10;
        formExplorer.Width = (Width / 3) - 10;
        formExplorer.Top = 90;
        formExplorer.Height = (Height / 2) - 50;
        cellExplorer.Left = ((Width / 3) * 2) - 10;
        cellExplorer.Width = (Width / 3) - 10;
        cellExplorer.Top = 50 + (Height / 2);
        cellExplorer.Height = (Height / 2) - 90;
        
        _cellEditor.Left = 10;
        _cellEditor.Width = ((Width / 3) * 2) - 20;
        _cellEditor.Top = 90;
        _cellEditor.Height = Height - 120;

        formExplorer.ResizeLock = false;
        cellExplorer.ResizeLock = false;
    }

    private void ToggleWireframe_OnClick(object sender, RoutedEventArgs e)
    {
        _vm.WireframeEnabled = !_vm.WireframeEnabled;
        _cellEditor.ToggleWireframe(_vm.WireframeEnabled);
    }

    private void About_OnClick(object sender, RoutedEventArgs e)
    {
        new AboutWindow
        {
            Owner = this,
            ShowInTaskbar = false
        }.ShowDialog();
    }

    private async void File_Save_OnClick(object sender, RoutedEventArgs e)
    {
        if (!_vm.PluginLoaded)
            return;

        try
        {
            await _pfm.SaveMod();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Could not save");
        }
    }
}