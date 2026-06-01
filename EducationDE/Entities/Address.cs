using System;
using System.Collections.Generic;

namespace EducationDE.Entities;

public partial class Address
{
    public int Addressid { get; set; }

    public string? Addressname { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
