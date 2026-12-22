namespace Labb_3_Anropa_Databas.DTO;


public record ApplicationCourseData : ApplicationViewData
{
    public required IReadOnlyList<CourseData> Courses { get; init; }
}
public record CourseData
{
    public required string Name { get; init; }
}
