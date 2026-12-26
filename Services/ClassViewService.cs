using Labb_3_Anropa_Databas.Data;
using Labb_3_Anropa_Databas.DTO.EduClasses.Get;
using Labb_3_Anropa_Databas.DTO.Student_Data;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.Models;
using Labb_3_Anropa_Databas.View;

namespace Labb_3_Anropa_Databas.Services;

public class ClassViewService : ViewService
{
    private ClassView? classView;

    /// <summary>
    /// Wires the class view's events to the service.
    /// </summary>
    public override void ServeView(AppView view)
    {
        if (view is not ClassView) throw new FormatException("Wrong view thre buddeh!");

        this.classView = view as ClassView;
        classView!.OnRequestAllClasses += FetchAllClasses;
        classView.OnRequestSortedClass += FetchStudents;
        classView!.OnNewView += OnNewView;
    }

    #region Fetch DB Data
    /// <summary>
    /// Fetches all classes from the database.
    /// </summary>
    private void FetchAllClasses()
    {
        var queryFunc = QueryBuilder.QueryClassesOrdered();
        OnStateDataUpdate?.Invoke(new DbReadRequest<Class>
        {
            OnDbResult = qr => AllClasses((DbReadResult<Class>)qr),
            QueryFunc = queryFunc,
        });
    }
    /// <summary>
    /// Fetches students for a class with the specified sorting.
    /// </summary>
    private void FetchStudents(EntitySorting entitySorting, int classID)
    {
        var sortingRules = EntitySortingHelper.EvaluateSorting(entitySorting);
        var query = QueryBuilder.QueryStudentsByClass_Ordered(classID, !sortingRules.Item2, sortingRules.Item1);
        OnStateDataUpdate?.Invoke(new DbReadRequest<Student>
        {
            OnDbResult = s => Students((DbReadResult<Student>)s),
            QueryFunc = query
        });
    }
    #endregion

    #region DB callback
    /// <summary>
    /// Builds the student list and sends it to the class view.
    /// </summary>
    private void Students(DbReadResult<Student> studentResult)
    {
        List<StudentData> studentList = [];
        foreach (var s in studentResult.ResultList)
        {
            StudentData studentData = new()
            {
                FirstName = s.FirstName,
                LastName = s.LastName
            };
            studentList.Add(studentData);
        }

        StudentViewData viewData = new()
        {
            StatusCode = studentResult.StatusCode,
            StudentList = studentList,
        };
        classView!.ServeSortedClass(viewData);
    }

    /// <summary>
    /// Builds the class list with the teacher's name and sends it to the class view.
    /// </summary>
    private void AllClasses(DbReadResult<Class> allClasses)
    {
        List<ClassData> classData = [];
        foreach (var c in allClasses.ResultList)
        {
            ClassData data = new()
            {
                ClassID = c.Id,
                Name = c.Name,
                TeacherName = c.Staff.FirstName + " " + c.Staff.LastName
            };
            classData.Add(data);
        }
        ClassViewData viewData = new()
        {
            StatusCode = allClasses.StatusCode,
            ClassList = classData,
        };

        classView!.ServeAllClasses(viewData);
    }

    #endregion

}
