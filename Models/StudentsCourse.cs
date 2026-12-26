using System;
using System.Collections.Generic;

namespace Labb_3_Anropa_Databas.Models;

public partial class StudentsCourse
{
    public int Id { get; set; }

    public int StudentsId { get; set; }

    public int CoursesId { get; set; }

    public int CourseStatusId { get; set; }

    public virtual CourseStatus CourseStatus { get; set; } = null!;

    public virtual Course Courses { get; set; } = null!;

    public virtual Grade? Grade { get; set; }

    public virtual Student Students { get; set; } = null!;
}
