using System;
using System.Collections.Generic;
using System.IO;
using Avalonia.Media.Imaging;

namespace EducationDE.Entities;

public partial class Product
{
    public string Productarticul { get; set; } = null!;

    public string? Productname { get; set; }

    public string? Productunit { get; set; }

    public decimal? Productprice { get; set; }

    public int? Supplier { get; set; }

    public int? Manufacturer { get; set; }

    public int? Category { get; set; }

    public int? Discount { get; set; }
    public string? DiscountText
    {
        get => Discount == null || Discount == 0? "" : Discount + "%";
    }

    public int? Countinstock { get; set; }

    public string? Description { get; set; }

    public string? Photopath { get; set; }

    public virtual Category? CategoryNavigation { get; set; }

    public virtual Manufacturer? ManufacturerNavigation { get; set; }

    public virtual ICollection<Orderproduct> Orderproducts { get; set; } = new List<Orderproduct>();

    public virtual Supplier? SupplierNavigation { get; set; }

    public string Background
    {
        get
        {
            if (Discount > 25)
            {
                return "#23E1EF";
            }
            if (Countinstock < 1)
            {
                return "#9F9F9F";
            }
            return "#ffffffff";
        }
    }

    public decimal? PriceNew
    {
        get
        {
            return Productprice-(Productprice*Discount/100);
        }
    }



    public Bitmap ImagePath
    {
        get
        {
            var imagePath=Path.Combine(Environment.CurrentDirectory,"import","picture.png");
            if (Photopath != null)
            {
                imagePath=Path.Combine(Environment.CurrentDirectory,"import",Photopath);
            }
            return new Bitmap(imagePath);
        }
    }
}
