using System;
using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.Data;

public sealed record WriteResult(StatusCode StatusCode, int AffectedRows) : QueryResult(StatusCode);
