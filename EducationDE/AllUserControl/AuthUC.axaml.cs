using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using EducationDE;
using EducationDE.AllUserControl;
using EducationDE.Entities;
using EducationDE.Models;
using MsBox.Avalonia;

namespace AllUserControl;

public partial class AuthUC : UserControl, IHasTitle
{
    public string GetTitle => "Авторизация";

    public AuthUC()
    {
        InitializeComponent();
        App.MainWindow.TitleTextBlock.Text=GetTitle;
        App.LoginUser=null;

    }

    private void LoginButton_OnClick(object? sender, RoutedEventArgs e)
    {
        User loginUser=Context.Connect.Users.FirstOrDefault(c=>c.Login==LoginTextBox.Text
                                                             &&c.Password==PasswordTextBox.Text);
        if (loginUser != null)
        {
            App.MainWindow.MainTextBlock.Text=loginUser.Lastname+" "+loginUser.Firstname+" "+loginUser.Middlename;
            App.LoginUser=loginUser;

            App.PrewiewUC.Push(this);
            App.MainWindow.MainContentControl.Content=new MainUC(loginUser);
            
        }
        else
        {
            var mess=MessageBoxManager.GetMessageBoxStandard("Ошибка","Неверные данные",MsBox.Avalonia.Enums.ButtonEnum.Ok,MsBox.Avalonia.Enums.Icon.Error);
            mess.ShowAsync();
        }
    }

      private void GuestButton_OnClick(object? sender, RoutedEventArgs e)
    {
        App.PrewiewUC.Push(this);
        App.MainWindow.MainContentControl.Content=new MainUC(null);
    }
}