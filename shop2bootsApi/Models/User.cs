using System;
using System.Collections.Generic;

namespace shop2bootsApi.Models;

public partial class User
{
    public int Id { get; set; }

    public int RoleEmloyeesFk { get; set; }

    public string Lastname { get; set; } = null!;

    public string Firstname { get; set; } = null!;

    public string? Patronymic { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual RolesEmployee RoleEmloyeesFkNavigation { get; set; } = null!;
}
