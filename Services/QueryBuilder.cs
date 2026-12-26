using System.Linq.Expressions;
using Labb_3_Anropa_Databas.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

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
        return q => q.Include(c => c.Staff).OrderBy(className);
    }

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
    public static Func<IQueryable<Staff>, IOrderedQueryable<Staff>> QueryAllStaffOrdered(bool firstName, bool desc)
    {
        Expression<Func<Staff, string>> name = s => firstName ? s.FirstName : s.LastName;

        return q =>
        {
            var staff = q.Include(s => s.Positions).AsNoTracking();
            return desc ? staff.OrderByDescending(name) : staff.OrderBy(name);
        };
    }
    public static Func<IQueryable<Course>, IOrderedQueryable<Course>> QueryCourseOnDateRangeAndSortAsc(DateOnly from, DateOnly to) => c => c.Where(d => d.StartDate > from && d.EndDate < to).OrderBy(d => d.StartDate);
    public static Func<IQueryable<Course>, IOrderedQueryable<Course>> QueryActiveCourses() => c => c.Where(d => d.StartDate < DateOnly.FromDateTime(DateTime.Now.Date) && d.EndDate > DateOnly.FromDateTime(DateTime.Now.Date)).OrderBy(d=>d.StartDate);
    public static Func<IQueryable<Staff>, IQueryable<Staff>> QueryStaffOnPosition(int positionID) => q => q.Where(s => s.PositionsId == positionID).Include(s => s.Positions).AsNoTracking();
    public static Func<IQueryable<Position>, IQueryable<Position>> QueryAllPositions() => q => q.Include(p => p.Department).AsNoTracking();
    public static Func<IQueryable<Department>, IQueryable<Department>> QueryAllDepartments() => q => q.Include(d => d.Positions).ThenInclude(p => p.Staff).AsNoTracking();
    public static Func<IQueryable<Staff>, IQueryable<Staff>> QueryStaffByDepartment(int departmentID) => q => q.Where(s => s.Positions.DepartmentId == departmentID).Include(s => s.Positions).AsNoTracking();
    public static Func<IQueryable<Position>, IQueryable<Position>> QueryPositionOnID(int id) => p => p.Where(x => x.Id == id).Take(1).AsNoTracking();
    public static Func<IQueryable<Staff>, IQueryable<Staff>> QueryAllStaff() => q => q.Include(s => s.Positions).AsNoTracking();
    public static Func<IQueryable<Class>, IQueryable<Class>> QueryClassOnID(int id) => c => c.Where(x => x.Id == id).Take(1).AsNoTracking();//skip tracking overhead since we¨re only reading the data, not going to use .SaveChange()
    public static Func<IQueryable<Student>, IQueryable<Student>> QueryStudentOnID(int id) => q => q.Where(s => s.Id == id).Take(1).AsNoTracking();
    public static Func<IQueryable<Course>, IQueryable<Course>> QueryCourseOnID(int id) => q => q.Where(c => c.Id == id).Take(1).AsNoTracking();
    public static Func<IQueryable<Staff>, IQueryable<Staff>> QueryStaffOnID(int id) => s => s.Where(staff => staff.Id == id).Take(1).AsNoTracking();
    public static Func<IQueryable<StudentsCourse>, IQueryable<StudentsCourse>> QueryStudentsCourseOnStudentAndCourse(int studentID, int courseID) => q => q.Where(sc => sc.StudentsId == studentID && sc.CoursesId == courseID).Take(1).AsNoTracking();
    public static Func<IQueryable<Grade>, IQueryable<Grade>> QueryGradeOnStudentsCourseID(int studentsCourseID) => g => g.Where(grade => grade.StudentsCoursesId == studentsCourseID).Take(1).AsNoTracking();
    public static Func<IQueryable<GradeValue>, IQueryable<GradeValue>> QueryGradeValueByGrade(string grade) => q => q.Where(gv => gv.Grade == grade).Take(1).AsNoTracking();

}
