using System;
using System.Collections.Generic;

namespace EducationDE.Entities;

public partial class Category
{
    public int Categoryid { get; set; }

    public string? Categoryname { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
