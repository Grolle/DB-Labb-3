using System;
using System.Collections.Generic;

namespace Labb_3_Anropa_Databas.Models;

public partial class Class
{
    public int Id { get; set; }

    public int StaffId { get; set; }

    public string Name { get; set; } = null!;

    public virtual Staff Staff { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
