using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.Data;

/// <summary>
/// Base class for the result of a database request.
/// </summary>
public abstract record QueryResult(StatusCode StatusCode);
