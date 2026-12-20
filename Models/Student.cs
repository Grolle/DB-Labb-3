using System;
using System.Collections.Generic;

namespace Labb_3_Anropa_Databas.Models;

public partial class Student
{
    public int Id { get; set; }

    public int? ClassId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string IdentityNr { get; set; } = null!;

    public virtual Class? Class { get; set; }

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual ICollection<StudentsCourse> StudentsCourses { get; set; } = new List<StudentsCourse>();
}
