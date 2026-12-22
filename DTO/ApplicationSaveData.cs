using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.DTO;

public record ApplicationSaveData
{
    public required DBInteractionType DbInteractionType { get; init; }
}
