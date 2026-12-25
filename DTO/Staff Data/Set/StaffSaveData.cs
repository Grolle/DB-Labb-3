namespace Labb_3_Anropa_Databas.DTO.Staff_Data;

public record class StaffSaveData : ApplicationSaveData
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required int PositionID { get; init; }
}
