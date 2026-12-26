using System;
using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.DTO;

public record ApplicationViewData
{
    public required StatusCode StatusCode { get; init; }    
}
