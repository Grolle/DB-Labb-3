namespace Labb_3_Anropa_Databas.DTO.Student_Data;

public record class StudentGradeSaveData : ApplicationSaveData
{
    public required int SutdentID { get; init; }
    public required string Grade { get; init; }
}
