using System;
using System.Collections.Generic;

namespace shop2bootsApi.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateOnly DataOrder { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public int OrderPointFk { get; set; }

    public int? UserFk { get; set; }

    public int Code { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<ComposionOrder> ComposionOrders { get; set; } = new List<ComposionOrder>();

    public virtual OrderPoint OrderPointFkNavigation { get; set; } = null!;

    public virtual User? UserFkNavigation { get; set; }
}
