using System;
using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.Data;

public sealed record DbWriteResult(StatusCode StatusCode, int AffectedRows) : QueryResult(StatusCode);
