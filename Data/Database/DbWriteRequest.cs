using Labb_3_Anropa_Databas.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Labb_3_Anropa_Databas.Data;

public class DbWriteRequest<T> : ApplicationDbRequest where T : class
{
    public required T Data { get; init; }
    public required DBInteractionType InteractionType { get; init; }

    /// <summary>
    /// Performs a create, update or delete operation, saves the changes and
    /// returns status. Database errors are translated to status codes.
    /// </summary>
    public override QueryResult Exectute(SchoolDBContext context)
    {
        try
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
        catch (DbUpdateException ex) when (ex.GetBaseException() is SqlException { Number: 547 })
        {
            return new DbWriteResult(StatusCode.ForeignKeyViolation, 0);
        }
        catch (NotSupportedException)
        {
            throw;
        }
        catch (Exception)
        {
            return new DbWriteResult(StatusCode.DatabaseError, 0);
        }
    }
}
