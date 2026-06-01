using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using EducationDE.Entities;
using EducationDE.Models;

namespace EducationDE.AllUserControl;

public partial class EditAddOrderUC : UserControl
{

    Order _order{get;set;}=new Order();
    public List<Address> addresses{get;set;}
    public List<Status> statuses{get;set;}

    public EditAddOrderUC(Order order)
    {
        InitializeComponent();
        _order=order;
        addresses=Context.Connect.Addresses.ToList();
        statuses=Context.Connect.Statuses.ToList();
        DateStart.SelectedDate=_order.Orderdate;
        DateStart.SelectedDate=_order.Orderdateissue;
        StatusComboBox.SelectedItem=_order.OrderstatusNavigation;
        AddressComboBox.SelectedItem=_order.OrderaddressNavigation;
        DataContext=this;
        // App.PrewiewUC=new OrderUC();

    }
    public EditAddOrderUC()
    {
        InitializeComponent();
        _order=new Order();
        addresses=Context.Connect.Addresses.ToList();
        statuses=Context.Connect.Statuses.ToList();
        DateStart.SelectedDate=_order.Orderdate;
        DateIssue.SelectedDate=_order.Orderdateissue;
        DataContext=this;
        // App.PrewiewUC=new OrderUC();
    }

     private void OkButton_OnClick(object? sender, RoutedEventArgs e)
    {
        _order.Orderdate=DateStart.SelectedDate.Value.Date;
        _order.Orderdateissue=DateIssue.SelectedDate.Value.Date;
        _order.OrderstatusNavigation=(Status)StatusComboBox.SelectedItem;
        _order.OrderaddressNavigation=(Address)AddressComboBox.SelectedItem;
        if (_order.Orderid == 0)
        {            
            Context.Connect.Orders.Add(_order);
        }
        else
        {
            Context.Connect.Orders.Update(_order);
        }
        Context.Connect.SaveChanges();
        App.MainWindow.MainContentControl.Content=new MainUC(null);
    }


}