
using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.Data;

public class ApplicationDbRequest
{
    public required Action<QueryResult> OnDbResult { get; set; }
    public virtual QueryResult Exectute(SchoolDBContext context)
    {
        return new DbWriteResult(StatusCode.Failed, 0);
    }
}
