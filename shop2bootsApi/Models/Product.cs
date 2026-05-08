using System;
using System.Collections.Generic;

namespace shop2bootsApi.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Articul { get; set; } = null!;

    public int ProductNameFk { get; set; }

    public string Measurement { get; set; } = null!;

    public decimal Price { get; set; }

    public int SupplierFk { get; set; }

    public int MakerFk { get; set; }

    public int CategoryGoodFk { get; set; }

    public int? CurrentDiscount { get; set; }

    public int QuantityInStock { get; set; }

    public string? Description { get; set; }

    public string? Photo { get; set; }

    public virtual CategoryGood CategoryGoodFkNavigation { get; set; } = null!;

    public virtual ICollection<ComposionOrder> ComposionOrders { get; set; } = new List<ComposionOrder>();

    public virtual Maker MakerFkNavigation { get; set; } = null!;

    public virtual ProductsName ProductNameFkNavigation { get; set; } = null!;

    public virtual Supplier SupplierFkNavigation { get; set; } = null!;
}
