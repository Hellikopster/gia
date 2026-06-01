using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using EducationDE.Entities;

namespace EducationDE;

public partial class App : Application
{


    public static MainWindow MainWindow;
    public static User LoginUser=new User();

    // public static UserControl PrewiewUC;
    public static Stack<UserControl> PrewiewUC = new();


    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}