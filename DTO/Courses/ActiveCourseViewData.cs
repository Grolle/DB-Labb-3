namespace Labb_3_Anropa_Databas.DTO.Courses;

public record class ActiveCourseViewData : ApplicationViewData
{
    public required IReadOnlyList<ActiveCourseData> Courses { get; init; }
}

public record ActiveCourseData
{
    public required int ID { get; init; }
    public required string Name { get; init; }
}