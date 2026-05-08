using System;
using System.Collections.Generic;

namespace shop2bootsApi.Models;

public partial class OrderPoint
{
    public int Id { get; set; }

    public int PostalCode { get; set; }

    public string City { get; set; } = null!;

    public string Address { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
