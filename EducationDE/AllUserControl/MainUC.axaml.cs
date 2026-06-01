using System.Collections.Generic;
using System.Linq;
using AllUserControl;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using EducationDE.Entities;
using EducationDE.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;

namespace EducationDE.AllUserControl;

public partial class MainUC : UserControl, IHasTitle
{

    public List<Product> ProductList{get;set;}=new List<Product>();
    public List<Category> categories{get;set;}=new List<Category>();

    public string GetTitle => "Товары";
    public User curUser;

    public MainUC(User loginUser)
    {
        curUser = loginUser;
        InitializeComponent();

        // App.PrewiewUC=new AuthUC();
        ProductList=Context.Connect.Products.Include(c=>c.CategoryNavigation)
                                            .Include(c=>c.ManufacturerNavigation)
                                            .Include(c=>c.SupplierNavigation)
                                            .ToList();


        categories=Context.Connect.Categories.ToList();
        


        if (loginUser == null || loginUser.Role == 3)
        {
            SearchPanel.IsVisible=false;
            ButtonPanel.IsVisible=false;
        }
        else if (loginUser.Role == 2) //менеджер
        {
            ButtonPanel.IsVisible=false;
        }
        else if(loginUser.Role == 1)
        {
            SearchPanel.IsVisible=true;
            ButtonPanel.IsVisible=true;
        }
        App.MainWindow.TitleTextBlock.Text=GetTitle;
    }

    private void Control_OnLoaded(object? sender, RoutedEventArgs e)
    {
       DataContext=this;
    }

    Product selectProduct;

    private void ProductListBox_OnSelectionChanged(object? sender, RoutedEventArgs e)
    {
      selectProduct=(Product)ProductListBox.SelectedItem;
    }


    private void AddButton_OnClick(object? sender, RoutedEventArgs e)
    {
        App.PrewiewUC.Push(this);
        App.MainWindow.MainContentControl.Content=new EditAddProductUC();
    }

     private void EditButton_OnClick(object? sender, RoutedEventArgs e)
    {
        App.PrewiewUC.Push(this);
        App.MainWindow.MainContentControl.Content=new EditAddProductUC(selectProduct);
    }

    private void DeleteButton_OnClick(object? sender, RoutedEventArgs e)
    {   
        var orderList=Context.Connect.Orderproducts.Include(c=>c.ProductNavigation).Where(c=>c.ProductNavigation.Productarticul==selectProduct.Productarticul).ToList();
        if(orderList.Count>0)
        {
            var mess=MessageBoxManager.GetMessageBoxStandard("Сообщение","Невозможно удалить товар, так как он присутствует в заказах",MsBox.Avalonia.Enums.ButtonEnum.Ok,MsBox.Avalonia.Enums.Icon.Info);
            mess.ShowAsync();
            return;
        }

        ProductList=Context.Connect.Products.Include(c=>c.CategoryNavigation)
                                            .Include(c=>c.ManufacturerNavigation)
                                            .Include(c=>c.SupplierNavigation)
                                            .ToList();

        if (Context.Connect.Orderproducts.FirstOrDefault(c => c.ProductNavigation.Productarticul == selectProduct.Productarticul) != null)
        {
            
        }
        else
        {
            Context.Connect.Products.Remove(selectProduct);
            Context.Connect.SaveChanges();

        }
                App.PrewiewUC.Push(this);
                App.MainWindow.MainContentControl.Content = new MainUC(curUser);
    }


     private void OrderButton_OnClick(object? sender, RoutedEventArgs e)
    {
        App.PrewiewUC.Push(this);
        App.MainWindow.MainContentControl.Content=new OrderUC();
    }



    private string categoryPar="";
    private string searchPar="";
    private int sort=0;

    private void SearchTextBox_OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        searchPar=SearchTextBox.Text;
        //вызов метода
        Search(categoryPar,searchPar);
    }

     private void CategoryComboBox_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        categoryPar=((Category)(CategoryComboBox.SelectedItem)).Categoryname;
        Search(categoryPar,searchPar);

    }

        private void SortButton_OnChecked(object? sender, RoutedEventArgs e)
    {
        if (SortUpButton.IsChecked == true)
        {
            sort=1;
        }
        if (SortDownButton.IsChecked == true)
        {
            sort=0;
        }
        Search(categoryPar,searchPar,sort);
    }

    private void ResetButton_OnClick(object? sender, RoutedEventArgs e)
    {
        App.PrewiewUC.Push(this);
        App.MainWindow.MainContentControl.Content=new MainUC(null);
    }

    void Search(string category, string search,int sort=-1)
    {
        ProductList = Context.Connect.Products.Include(c => c.CategoryNavigation).Where(c =>
                c.CategoryNavigation.Categoryname.Contains(categoryPar) && c.Productname.Contains(searchPar)).ToList();
        if (sort == 1)
        {
            ProductList=ProductList.OrderBy(c=>c.Countinstock).ToList();
        }
        if (sort == 0)
        {
            ProductList=ProductList.OrderByDescending(c=>c.Countinstock).ToList();
        }
        ProductListBox.ItemsSource=ProductList;
        if (ProductList.Count == 0)
        {
            // var mess=MessageBoxManager.GetMessageBoxStandard("Сообщение","Отсутствуют",MsBox.Avalonia.Enums.ButtonEnum.Ok,MsBox.Avalonia.Enums.Icon.Info);
            // mess.ShowAsync();
        }
    }
        
}