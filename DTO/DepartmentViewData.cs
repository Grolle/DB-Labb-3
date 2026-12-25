namespace Labb_3_Anropa_Databas.DTO;

public record class DepartmentViewData : ApplicationViewData
{
    public required IReadOnlyList<DepartmentData> DepartmentList;
}

public record DepartmentData
{
    public required int DepartmentID { get; init; }
    public required string Name { get; init; }
    public required int EmployeeCount { get; init; }
}

