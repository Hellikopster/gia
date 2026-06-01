using System;
using System.IO;
using System.Linq;
using AllUserControl;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using EducationDE.AllUserControl;

namespace EducationDE;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        App.MainWindow=this;
        App.MainWindow.MainContentControl.Content=new AuthUC();
        IconImage.Source=new Bitmap(Path.Combine(Environment.CurrentDirectory, "import", "Icon.png"));
    }

    private void BackButton_OnClick(object? sender, RoutedEventArgs e)
    {
        GoBack();
    }

    public void GoBack()
    {
        if(App.PrewiewUC.Count == 0) return;
        
        var curUC = App.PrewiewUC.Pop();
        if(curUC is IHasTitle)
        {
            TitleTextBlock.Text = ((IHasTitle)curUC).GetTitle;
        }
        App.MainWindow.MainContentControl.Content=curUC;
    }
}