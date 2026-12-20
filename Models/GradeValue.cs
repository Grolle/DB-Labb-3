using System;
using System.Collections.Generic;

namespace Labb_3_Anropa_Databas.Models;

public partial class GradeValue
{
    public int Id { get; set; }

    public string Grade { get; set; } = null!;

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
