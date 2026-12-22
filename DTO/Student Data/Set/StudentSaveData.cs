namespace Labb_3_Anropa_Databas.DTO.Student_Data;

public record class StudentSaveData : ApplicationSaveData
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string? IdentityNumber { get; init; }
    public required int ClassID { get; init; }
}
