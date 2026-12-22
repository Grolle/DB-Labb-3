using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.Data;

public class DbWriteRequest<T> : ApplicationDbRequest where T : class
{
    public required T Data { get; init; }
    public required DBInteractionType InteractionType { get; init; }

    public override QueryResult Exectute(SchoolDBContext context)
    {
        var dbSet = context.Set<T>(); //return cached dbset for the T class thats defined
        switch (InteractionType)
        {
            case DBInteractionType.Create:
                dbSet.Add(Data);
                break;
            case DBInteractionType.Update:
                dbSet.Update(Data);
                break;
            case DBInteractionType.Delete:
                dbSet.Remove(Data);
                break;
            default:
                throw new NotSupportedException($"{InteractionType} is not supported!");
        }

        var AffectedRows = context.SaveChanges();

        return new DbWriteResult(AffectedRows > 0 ? StatusCode.Success : StatusCode.Failed, AffectedRows);
    }
}
