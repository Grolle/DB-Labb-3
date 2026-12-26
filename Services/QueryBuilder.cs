using System.Linq.Expressions;
using Labb_3_Anropa_Databas.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Labb_3_Anropa_Databas.Services;

public class QueryBuilder
{

    /*
    Notes to myself since I had not worked with expressions or closures before. An Expression is a stored
    representation of executable code in an object that EF Core can read at runtime (unlike Func or Action,
    which are references to code that can be executed at runtime).
    Queryable's LINQ methods expect expressions so that the query can be built and executed against the DbContext.
    A closure means a Func can reference data outside its own context as long as it is created in the same scope.
    In this case the expression belongs to the returned Func's closure and can be used when the Func is later
    executed, because the compiler keeps a reference to it even outside the scope.
    */
    /// <summary>
    /// Creates a sorting function for students by first or last name.
    /// </summary>
    public static Func<IQueryable<Student>, IOrderedQueryable<Student>> QuerySortStudentName(bool desc, bool orderByFirstName)
    {
        Expression<Func<Student, string>> name = s => orderByFirstName ? s.FirstName : s.LastName;
        return desc ? q => q.OrderByDescending(name) : q => q.OrderBy(name);
    }

    /// <summary>
    /// Fetches all classes sorted by name and includes each class's teacher.
    /// </summary>
    public static Func<IQueryable<Class>, IOrderedQueryable<Class>> QueryClassesOrdered()
    {
        Expression<Func<Class, string>> className = c => c.Name;
        return q => q.Include(c => c.Staff).OrderBy(className);
    }

    /// <summary>
    /// Fetches students in a class, sorted by first or last name.
    /// </summary>
    public static Func<IQueryable<Student>, IOrderedQueryable<Student>> QueryStudentsByClass_Ordered(int classID, bool desc, bool orderByFirstName)
    {
        Expression<Func<Student, string>> name = n => orderByFirstName ? n.FirstName : n.LastName;
        //neat way of packaging the return to use ternary operators and make it readable, thanks to codex.
        return q =>
        {
            var filtered = q.Where(s => s.Class != null).Where(s => s.ClassId == classID);
            return desc ? filtered.OrderByDescending(name) : filtered.OrderBy(name);
        };
    }
    /// <summary>
    /// Fetches all students with class, courses and grades, sorted by first or last name.
    /// </summary>
    public static Func<IQueryable<Student>, IOrderedQueryable<Student>> QueryAllStudent_Ordered(bool orderByFirstName, bool desc)
    {
        Expression<Func<Student, string>> name = s => orderByFirstName ? s.FirstName : s.LastName;
        return q =>
        {
            var students = q
                .Include(s => s.Class)
                .Include(s => s.StudentsCourses).ThenInclude(sc => sc.Courses)
                .Include(s => s.StudentsCourses).ThenInclude(sc => sc.Grade).ThenInclude(g => g.GradeValue)
                .AsNoTracking();
            return desc ? students.OrderByDescending(name) : students.OrderBy(name);
        };
    }
    /// <summary>
    /// Fetches all staff with their position, sorted by first or last name.
    /// </summary>
    public static Func<IQueryable<Staff>, IOrderedQueryable<Staff>> QueryAllStaffOrdered(bool firstName, bool desc)
    {
        Expression<Func<Staff, string>> name = s => firstName ? s.FirstName : s.LastName;

        return q =>
        {
            var staff = q.Include(s => s.Positions).AsNoTracking();
            return desc ? staff.OrderByDescending(name) : staff.OrderBy(name);
        };
    }
    /// <summary>
    /// Fetches courses within a date range, sorted by start date.
    /// </summary>
    public static Func<IQueryable<Course>, IOrderedQueryable<Course>> QueryCourseOnDateRangeAndSortAsc(DateOnly from, DateOnly to) => c => c.Where(d => d.StartDate > from && d.EndDate < to).OrderBy(d => d.StartDate);

    /// <summary>
    /// Fetches courses running today, sorted by start date.
    /// </summary>
    public static Func<IQueryable<Course>, IOrderedQueryable<Course>> QueryActiveCourses() => c => c.Where(d => d.StartDate < DateOnly.FromDateTime(DateTime.Now.Date) && d.EndDate > DateOnly.FromDateTime(DateTime.Now.Date)).OrderBy(d=>d.StartDate);

    /// <summary>
    /// Fetches staff for a position including the position.
    /// </summary>
    public static Func<IQueryable<Staff>, IQueryable<Staff>> QueryStaffOnPosition(int positionID) => q => q.Where(s => s.PositionsId == positionID).Include(s => s.Positions).AsNoTracking();

    /// <summary>
    /// Fetches all positions including their department.
    /// </summary>
    public static Func<IQueryable<Position>, IQueryable<Position>> QueryAllPositions() => q => q.Include(p => p.Department).AsNoTracking();

    /// <summary>
    /// Fetches all departments with positions and staff.
    /// </summary>
    public static Func<IQueryable<Department>, IQueryable<Department>> QueryAllDepartments() => q => q.Include(d => d.Positions).ThenInclude(p => p.Staff).AsNoTracking();

    /// <summary>
    /// Fetches staff in a department including their position.
    /// </summary>
    public static Func<IQueryable<Staff>, IQueryable<Staff>> QueryStaffByDepartment(int departmentID) => q => q.Where(s => s.Positions.DepartmentId == departmentID).Include(s => s.Positions).AsNoTracking();

    /// <summary>
    /// Fetches a position by ID.
    /// </summary>
    public static Func<IQueryable<Position>, IQueryable<Position>> QueryPositionOnID(int id) => p => p.Where(x => x.Id == id).Take(1).AsNoTracking();

    /// <summary>
    /// Fetches all staff including their position.
    /// </summary>
    public static Func<IQueryable<Staff>, IQueryable<Staff>> QueryAllStaff() => q => q.Include(s => s.Positions).AsNoTracking();

    /// <summary>
    /// Fetches a class by ID.
    /// </summary>
    public static Func<IQueryable<Class>, IQueryable<Class>> QueryClassOnID(int id) => c => c.Where(x => x.Id == id).Take(1).AsNoTracking();//skip tracking overhead since we¨re only reading the data, not going to use .SaveChange()

    /// <summary>
    /// Fetches a student by ID.
    /// </summary>
    public static Func<IQueryable<Student>, IQueryable<Student>> QueryStudentOnID(int id) => q => q.Where(s => s.Id == id).Take(1).AsNoTracking();

    /// <summary>
    /// Fetches a course by ID.
    /// </summary>
    public static Func<IQueryable<Course>, IQueryable<Course>> QueryCourseOnID(int id) => q => q.Where(c => c.Id == id).Take(1).AsNoTracking();

    /// <summary>
    /// Fetches a staff member by ID.
    /// </summary>
    public static Func<IQueryable<Staff>, IQueryable<Staff>> QueryStaffOnID(int id) => s => s.Where(staff => staff.Id == id).Take(1).AsNoTracking();

    /// <summary>
    /// Fetches the link between a student and a course.
    /// </summary>
    public static Func<IQueryable<StudentsCourse>, IQueryable<StudentsCourse>> QueryStudentsCourseOnStudentAndCourse(int studentID, int courseID) => q => q.Where(sc => sc.StudentsId == studentID && sc.CoursesId == courseID).Take(1).AsNoTracking();

    /// <summary>
    /// Fetches the grade for a student course.
    /// </summary>
    public static Func<IQueryable<Grade>, IQueryable<Grade>> QueryGradeOnStudentsCourseID(int studentsCourseID) => g => g.Where(grade => grade.StudentsCoursesId == studentsCourseID).Take(1).AsNoTracking();

    /// <summary>
    /// Fetches the grade value for a letter, for example A-F.
    /// </summary>
    public static Func<IQueryable<GradeValue>, IQueryable<GradeValue>> QueryGradeValueByGrade(string grade) => q => q.Where(gv => gv.Grade == grade).Take(1).AsNoTracking();

}
