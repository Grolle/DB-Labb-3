using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.Data;

public record class DbReadResult<T>(StatusCode StatusCode, IReadOnlyList<T> ResultList) : QueryResult(StatusCode) where T : class;