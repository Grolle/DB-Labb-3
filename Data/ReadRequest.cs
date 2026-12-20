using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.Data;

public class ReadRequest<T> : ApplicationDbRequest where T : class
{
    public required Func<IQueryable<T>, IQueryable<T>> QueryFunc { get; init; }
    public override QueryResult Exectute(SchoolDBContext context)
    {
        var dbSet = context.Set<T>();
        var query = QueryFunc(dbSet);
        var entityList = query.ToList();
        StatusCode status = entityList.Count > 0 ? StatusCode.Success : StatusCode.Failed;
        var result = new ReadResult<T>(status, entityList);

        return result;
    }
}
