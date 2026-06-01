using System;
using System.Collections.Generic;

namespace EducationDE.Entities;

public partial class Status
{
    public int Statusid { get; set; }

    public string? Statusname { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
