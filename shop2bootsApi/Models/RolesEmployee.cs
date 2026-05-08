using System;
using System.Collections.Generic;

namespace shop2bootsApi.Models;

public partial class RolesEmployee
{
    public int Id { get; set; }

    public string Role { get; set; } = null!;

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
