namespace Labb_3_Anropa_Databas.DTO.Student_Data;

public record class StudentViewData : ApplicationViewData
{
    public required IReadOnlyList<StudentData> StudentList { get; init; }
}

public record StudentData
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
}
