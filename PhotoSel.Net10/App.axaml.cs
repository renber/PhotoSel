using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using PhotoSel.Net10.ViewModels;
using PhotoSel.Services;

namespace PhotoSel.Net10;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow()
            {
                DataContext = new MainViewModel(new DefaultPhotoCache(), new DefaultDialogService())
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}