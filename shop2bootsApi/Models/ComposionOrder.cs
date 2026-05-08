using System;
using System.Collections.Generic;

namespace shop2bootsApi.Models;

public partial class ComposionOrder
{
    public int Id { get; set; }

    public int OrderFk { get; set; }

    public string Articul { get; set; } = null!;

    public int Quantity { get; set; }

    public int ProductFk { get; set; }

    public virtual Order OrderFkNavigation { get; set; } = null!;

    public virtual Product ProductFkNavigation { get; set; } = null!;
}
