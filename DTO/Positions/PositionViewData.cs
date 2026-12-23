namespace Labb_3_Anropa_Databas.DTO.Positions;

public record class PositionViewData : ApplicationViewData
{
    public IReadOnlyList<PositionData>? PositionsList { get; init; }
}

public record PositionData
{
    public required int ID { get; init; }
    public required string Name { get; init;}
}
