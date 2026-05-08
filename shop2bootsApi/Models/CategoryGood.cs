using System;
using System.Collections.Generic;

namespace shop2bootsApi.Models;

public partial class CategoryGood
{
    public int Id { get; set; }

    public string Category { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
