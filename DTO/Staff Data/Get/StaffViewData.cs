namespace Labb_3_Anropa_Databas.DTO.Staff_Data;

public record StaffViewData : ApplicationViewData
{
    public required IReadOnlyList<StaffData> StaffList; 
}

public record StaffData
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Position { get; init; }
    public required int PositionID { get; init; }
}

