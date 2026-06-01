using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using EducationDE.Entities;
using EducationDE.Models;
using Microsoft.EntityFrameworkCore;

namespace EducationDE.AllUserControl;

public partial class OrderUC : UserControl, IHasTitle
{
    public List<Order> OrderList{get;set;}=new List<Order>();

    public string GetTitle => "Заказы";

    public OrderUC()
    {
        InitializeComponent();
        OrderList=Context.Connect.Orders.Include(c=>c.OrderstatusNavigation)
                                        .Include(c=>c.OrderaddressNavigation).ToList();
        App.MainWindow.TitleTextBlock.Text=GetTitle;
    }

    private void Control_OnLoaded(object? sender, RoutedEventArgs e)
    {
        DataContext = this;
    }


    private void AddButton_OnClick(object? sender, RoutedEventArgs e)
    {
        App.MainWindow.MainContentControl.Content=new EditAddOrderUC();
    }

     private void EditButton_OnClick(object? sender, RoutedEventArgs e)
    {
        App.MainWindow.MainContentControl.Content=new EditAddOrderUC(selectedOrder);
    }

    private void DeleteButton_OnClick(object? sender, RoutedEventArgs e)
    {        
        Context.Connect.Orders.Remove(selectedOrder);
        Context.Connect.SaveChanges();
        App.MainWindow.MainContentControl.Content=new OrderUC();
    }
    
    Order selectedOrder;
    private void ProductListBox_OnSelectionChanged(object? sender, RoutedEventArgs e)
    {        
        selectedOrder=(Order)OrderListBox.SelectedItem;
    }
}