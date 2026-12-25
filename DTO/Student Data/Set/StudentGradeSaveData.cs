namespace Labb_3_Anropa_Databas.DTO.Student_Data;

public record class StudentGradeSaveData : ApplicationSaveData
{
    public required int StudentID { get; init; }
    public required int CoursesID { get; init; }
    public required int StaffID { get; init; }
    public required string Grade { get; init; }
    public required DateTime GradeDate { get; init; }
}
