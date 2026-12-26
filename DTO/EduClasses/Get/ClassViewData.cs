namespace Labb_3_Anropa_Databas.DTO.EduClasses.Get;

public record class ClassViewData : ApplicationViewData
{
    public required IReadOnlyList<ClassData> ClassList;
}

public record ClassData
{
    public required int ClassID { get; init; }
    public required string Name { get; init; }
    public required string TeacherName { get; init; }
}
