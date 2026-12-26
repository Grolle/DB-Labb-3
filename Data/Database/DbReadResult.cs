using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.Data;

/// <summary>
/// The result of a database read with status and a list of matches.
/// </summary>
public record class DbReadResult<T>(StatusCode StatusCode, IReadOnlyList<T> ResultList) : QueryResult(StatusCode) where T : class;
