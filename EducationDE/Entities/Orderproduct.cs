using System;
using System.Collections.Generic;

namespace EducationDE.Entities;

public partial class Orderproduct
{
    public int Orderproductid { get; set; }

    public int? Order { get; set; }

    public string? Product { get; set; }

    public int? Orderproductcount { get; set; }

    public virtual Order? OrderNavigation { get; set; }

    public virtual Product? ProductNavigation { get; set; }
}
