using System;
using System.Collections.Generic;

namespace Labb_3_Anropa_Databas.Models;

public partial class CourseStatus
{
    public int Id { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<StudentsCourse> StudentsCourses { get; set; } = new List<StudentsCourse>();
}
