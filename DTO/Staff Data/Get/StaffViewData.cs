namespace Labb_3_Anropa_Databas.DTO.Staff_Data;

public record StaffViewData : ApplicationViewData
{

}

public record StaffData
{
    public required string FullName { get; init; }
    public required string Position { get; init; }
}

