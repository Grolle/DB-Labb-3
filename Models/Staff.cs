using System;
using System.Collections.Generic;

namespace Labb_3_Anropa_Databas.Models;

public partial class Staff
{
    public int Id { get; set; }

    public int PositionsId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual Position Positions { get; set; } = null!;
}
