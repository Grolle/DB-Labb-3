using System;
using System.Collections.Generic;

namespace Labb_3_Anropa_Databas.Models;

public partial class Position
{
    public int Id { get; set; }

    public string Position1 { get; set; } = null!;

    public virtual ICollection<Staff> Staff { get; set; } = new List<Staff>();
}
