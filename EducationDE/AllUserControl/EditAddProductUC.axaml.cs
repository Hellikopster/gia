using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using EducationDE.Entities;
using EducationDE.Models;
using MsBox.Avalonia;

namespace EducationDE.AllUserControl;

public partial class EditAddProductUC : UserControl, IHasTitle
{
    public Product _product{get;set;}=new Product();
    public List<Category> categories{get;set;}
    public List<Supplier> suppliers{get;set;}
    public List<Manufacturer> manufacturers{get;set;}

    public string? StrPrice {get;set;}
    public string? StrCount {get;set;}
    public string? StrDiscount {get;set;}

    bool isAdd;

    public string GetTitle => "Товары";
    //создание
    public EditAddProductUC()
    {
        isAdd = true;
        InitializeComponent();
        _product=new Product();
        categories=Context.Connect.Categories.ToList();
        suppliers=Context.Connect.Suppliers.ToList();
        manufacturers=Context.Connect.Manufacturers.ToList();
        DataContext=this;

    }
    //изменение
     public EditAddProductUC(Product product)
    {
        isAdd = false;
        InitializeComponent();
        _product=product;
        StrPrice = _product.Productprice.ToString();
        StrCount = _product.Countinstock.ToString();
        StrDiscount = _product.Discount.ToString();
        categories=Context.Connect.Categories.ToList();
        suppliers=Context.Connect.Suppliers.ToList();
        manufacturers=Context.Connect.Manufacturers.ToList();
        DataContext=this;
    }

    private void ShowMessage(string message)
    {
        var mess=MessageBoxManager.GetMessageBoxStandard("Ошибка",message,MsBox.Avalonia.Enums.ButtonEnum.Ok,MsBox.Avalonia.Enums.Icon.Error);
        mess.ShowAsync();
    }

    private bool CheckValidFields()
    {
        //проверка
        if(_product.Productunit == null 
        || StrPrice == null
        || StrDiscount == null
        || StrCount == null
        || _product.Description == null
        || _product.Productunit == null
        || _product.ManufacturerNavigation == null
        || _product.SupplierNavigation == null
        || _product.CategoryNavigation == null
        || _product.Productarticul == null
        )
        {
            ShowMessage("Не все поля заполнены");
            return false;
        }

        
        try
        {
            int count=int.Parse(StrCount);
            if(count >= 0)
            {
                _product.Countinstock = count;
            }
            else
            {
                ShowMessage("Количество на складе указано не корректно");
                return false;
            }
        }catch(Exception){}

        try
        {
            int discount = int.Parse(StrCount);
            if(discount >= 0 && discount <= 100)
            {
                _product.Discount = discount;
            }
            else
            {
                ShowMessage("Скидка указана не корректно");
                return false;
            }
        }
        catch (Exception){}

        try
        {
            decimal price=decimal.Parse(StrPrice);
            if(price >= 0)
            {
                _product.Productprice = price;
            }
            else
            {
                ShowMessage("Цена указана не корректно");
                return false;
            }
        }catch(Exception){}

        
        

        Move();
        return true;
    }

    private void OkButton_OnClick(object? sender, RoutedEventArgs e)
    {
        // if (_product.Productarticul == null)
        // {
        //     Move();
        //     _product.Productarticul=(int.Parse(Context.Connect.Products.ToList().Last().Productarticul)+1).ToString();
            
        // }
        
        if(!CheckValidFields()) return;

        if (isAdd)
        {
            Context.Connect.Products.Add(_product);
        }
        else
        {
            Context.Connect.Products.Update(_product);
        }
        

        Context.Connect.SaveChanges();
        App.MainWindow.GoBack();
        //  App.MainWindow.MainContentControl.Content = new MainUC(null);
    }



    private void Move()
    {
        if(_product.Photopath == null)
        {
            _product.Photopath = Path.Combine(Environment.CurrentDirectory,"import","picture.png");
        }
        FileInfo fileInfo=new FileInfo(_product.Photopath);
        if (!File.Exists(Path.Combine(Environment.CurrentDirectory, "import", fileInfo.Name)))
        {
            File.Move(_product.Photopath,Path.Combine(Environment.CurrentDirectory, "import", fileInfo.Name));
        }
        _product.Photopath=fileInfo.Name;
    }

     private void PhotoButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var imagePath=PathTextBox.Text;
        if (File.Exists(imagePath))
        {
            _product.Photopath=imagePath;
            PhotoImage.DataContext=_product.ImagePath;
        }

    }


}