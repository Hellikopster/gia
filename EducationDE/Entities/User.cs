using System;
using System.Collections.Generic;

namespace EducationDE.Entities;

public partial class User
{
    public int Userid { get; set; }

    public int? Role { get; set; }

    public string? Login { get; set; }

    public string? Password { get; set; }

    public string? Firstname { get; set; }

    public string? Lastname { get; set; }

    public string? Middlename { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Role? RoleNavigation { get; set; }
}
