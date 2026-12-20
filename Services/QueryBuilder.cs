using System.Linq.Expressions;
using Labb_3_Anropa_Databas.Models;

namespace Labb_3_Anropa_Databas.Services;

public class QueryBuilder
{

    /*
    noteringar till mig själv då ja inte kommit i kontakt med expressions eller closure förut. Expressions är nedsparad representation av körbar kod i objekt som ef core kan -läsa- under runtime (till skillnad från Func eller Action som är referenser till kod som kan -köras- under runtime).
    Queryable ('s linq-metoder) förväntar sig expressions för att kunna bygga upp queryn som ska köras i dbcontext. 
    Closure innebär att Func kan referera till data som ligger utanför sitt egna kontext sålänge de skapas upp under samma scope. Expression i detta fall tillhör den returnerade func's closure och kommer kunna användas när func sedan körs då kompilatorn har en referens till den även utanför scopet.
    */
    public static Func<IQueryable<Student>, IOrderedQueryable<Student>> QuerySortStudentName(bool desc, bool orderByFirstName)
    {
        Expression<Func<Student, string>> name = s => orderByFirstName ? s.FirstName : s.LastName;
        return desc ? q => q.OrderByDescending(name) : q => q.OrderBy(name);
    }

    public static Func<IQueryable<Class>, IOrderedQueryable<Class>> QueryClassesOrdered()
    {
        Expression<Func<Class, string>> className = c => c.Name;
        return q => q.OrderBy(className);
    }

    public static Func<IQueryable<Class>, IQueryable<Class>> QueryClassOnID(int id)
    {
        return c => c.Where(x => x.Id == id).Take(1);
    }

    public static Func<IQueryable<Student>, IOrderedQueryable<Student>> QueryStudentsByClassOrderByName(int classID, bool desc, bool orderByFirstName)
    {
        Expression<Func<Student, string>> name = n => orderByFirstName ? n.FirstName : n.LastName;

        //neat way of packaging the return to use ternary operators and make it readable, thanks to codex.
        return q =>
        {
            var filtered = q.Where(s => s.Class != null).Where(s => s.Class!.Id == classID);
            return desc ? filtered.OrderByDescending(name) : filtered.OrderBy(name);
        };
    }

    public static Func<IQueryable<Staff>, IQueryable<Staff>> QueryStaffOnPosition(int positionID)
    {
        return q => q.Where(s => s.Positions.Id == positionID);
    }

    public static Func<IQueryable<Position>, IQueryable<Position>> QueryAllPositions() => p => p;

    public static Func<IQueryable<Staff>, IQueryable<Staff>> QueryAllStaff() => s => s;

    public Func<IQueryable<Staff>, IQueryable<Staff>> QueryAllStaffOnPositionID(int positionID)
    {
        return s => s.Where(x => x.PositionsId == positionID);
    }
}
