using System;
using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.Data;

/// <summary>
/// The result of a database write with status and number of affected rows.
/// </summary>
public sealed record DbWriteResult(StatusCode StatusCode, int AffectedRows) : QueryResult(StatusCode);
