using System;
using System.Collections.Generic;

namespace shop2bootsApi.Models;

public partial class ProductsName
{
    public int Id { get; set; }

    public string ProductName { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
