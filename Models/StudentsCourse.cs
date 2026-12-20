using System;
using System.Collections.Generic;

namespace Labb_3_Anropa_Databas.Models;

public partial class StudentsCourse
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
