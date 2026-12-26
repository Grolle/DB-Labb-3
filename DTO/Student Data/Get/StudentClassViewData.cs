using System;
using Labb_3_Anropa_Databas.Models;

namespace Labb_3_Anropa_Databas.DTO;

public record StudentClassViewData : ApplicationViewData
{
    public required IReadOnlyList<StudentClassData> Students { get; init; }
}

public record StudentClassData
{
    public required int StudentID{ get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public IReadOnlyList<StudentCourseData>? RegisteredCourses { get; init; }
    public required string ClassName { get; init; } 
}

public record StudentCourseData
{
    public required string Name { get; init; }
    public string? Grade { get; init; }
}
