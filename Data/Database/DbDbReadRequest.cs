using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.Data;

public class DbReadRequest<T> : ApplicationDbRequest where T : class
{
    public required Func<IQueryable<T>, IQueryable<T>> QueryFunc { get; init; }

    /// <summary>
    /// Runs a read query and returns the matches with status. Database errors are caught
    /// and is returned as <see cref="StatusCode.DatabaseError"/>.
    /// </summary>
    public override QueryResult Exectute(SchoolDBContext context)
    {
        try
        {
            var dbSet = context.Set<T>();
            var query = QueryFunc(dbSet);
            var entityList = query.ToList();
            StatusCode status = entityList.Count > 0 ? StatusCode.Success : StatusCode.Failed;
            var result = new DbReadResult<T>(status, entityList);

            return result;
        }
        catch (Exception)
        {
            return new DbReadResult<T>(StatusCode.DatabaseError, Array.Empty<T>());
        }
    }
}
