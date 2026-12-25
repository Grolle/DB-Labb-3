using System;
using System.Collections.Generic;

namespace Labb_3_Anropa_Databas.Models;

public partial class Grade
{
    public int Id { get; set; }

    public int StudentsCoursesId { get; set; }

    public int StaffId { get; set; }

    public int GradeValueId { get; set; }

    public DateOnly GradeDate { get; set; }

    public virtual GradeValue GradeValue { get; set; } = null!;

    public virtual Staff Staff { get; set; } = null!;

    public virtual StudentsCourse StudentsCourses { get; set; } = null!;
}
