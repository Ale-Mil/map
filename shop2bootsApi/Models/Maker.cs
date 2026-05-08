using System;
using System.Collections.Generic;

namespace shop2bootsApi.Models;

public partial class Maker
{
    public int Id { get; set; }

    public string Maker1 { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
