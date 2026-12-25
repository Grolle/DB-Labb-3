using System;
using System.Collections.Generic;

namespace Labb_3_Anropa_Databas.Models;

public partial class Department
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Position> Positions { get; set; } = new List<Position>();
}
