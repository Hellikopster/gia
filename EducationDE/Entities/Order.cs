using System;
using System.Collections.Generic;

namespace EducationDE.Entities;

public partial class Order
{
    public int Orderid { get; set; }

    public int? Orderstatus { get; set; }

    public int? Orderaddress { get; set; }

    public DateTime? Orderdate { get; set; }

    public DateTime? Orderdateissue { get; set; }

    public int? Orderuser { get; set; }

    public int? Ordercode { get; set; }

    public virtual Address? OrderaddressNavigation { get; set; }

    public virtual ICollection<Orderproduct> Orderproducts { get; set; } = new List<Orderproduct>();

    public virtual Status? OrderstatusNavigation { get; set; }

    public virtual User? OrderuserNavigation { get; set; }
}
