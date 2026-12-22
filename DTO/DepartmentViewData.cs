namespace Labb_3_Anropa_Databas.DTO;

public record class DepartmentViewData : ApplicationViewData
{

}

public record DepartmentData
{
    public required string Name { get; init; }
    public required int EmployeeCount { get; init; }
}

