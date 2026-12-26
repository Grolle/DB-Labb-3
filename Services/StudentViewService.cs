using Labb_3_Anropa_Databas.Data;
using Labb_3_Anropa_Databas.DTO;
using Labb_3_Anropa_Databas.DTO.Student_Data;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.Models;
using Labb_3_Anropa_Databas.View;

namespace Labb_3_Anropa_Databas.Services;

public class StudentViewService : ViewService
{
    private StudentView? studentView;

    public override void ServeView(AppView view)
    {
        if (view is not StudentView) throw new FormatException("Expecting a StudentView");

        studentView = view as StudentView;

        studentView!.OnAddStudent += AddStudent;
        studentView!.OnCheckClassID += CheckOnClassID;
        studentView!.OnFetchAllStudents += FetchAllStudents;
        studentView!.OnNewView += OnNewView;
    }

    private void AddStudent(StudentSaveData studentData)
    {
        Student student = new()
        {
            FirstName = studentData.FirstName,
            LastName = studentData.LastName,
            IdentityNr = studentData.IdentityNumber,
            ClassId = studentData.ClassID,
        };
        OnStateDataUpdate?.Invoke(new DbWriteRequest<Student>
        {
            OnDbResult = wr => StudentAdded((DbWriteResult)wr),
            Data = student,
            InteractionType = DBInteractionType.Create,
        });
    }

    private void CheckOnClassID(int id)
    {
        var query = QueryBuilder.QueryClassOnID(id);
        OnStateDataUpdate?.Invoke(new DbReadRequest<Class>
        {
            OnDbResult = s => ClassOnId((DbReadResult<Class>)s),
            QueryFunc = query,
        });
    }
    private void FetchAllStudents(EntitySorting sorting)
    {
        var sort = EntitySortingHelper.EvaluateSorting(sorting);
        var query = QueryBuilder.QueryAllStudent_Ordered(sort.Item1, !sort.Item2);

        OnStateDataUpdate?.Invoke(new DbReadRequest<Student>
        {
            OnDbResult = s => AllStudents((DbReadResult<Student>)s),
            QueryFunc = query,
        });
    }
    private void AllStudents(DbReadResult<Student> students)
    {
        List<StudentClassData> studentData = [];

        foreach (var s in students.ResultList)
        {
            List<StudentCourseData> courses = [];
            foreach (var c in s.StudentsCourses)
            {
                courses.Add(new StudentCourseData
                {
                    Name = c.Courses.Name,
                    Grade = c.Grade?.GradeValue.Grade
                });
            }
            studentData.Add(new StudentClassData
            {
                StudentID = s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                ClassName = s.Class?.Name ?? "No class",
                RegisteredCourses = courses.Count > 0 ? courses : null,
            });
        }

        StudentClassViewData viewData = new()
        {
            StatusCode = students.StatusCode,
            Students = studentData,
        };

        studentView!.AllStudents(viewData);
    }

    private void StudentAdded(DbWriteResult studentWriteResult)
    {
        studentView!.StudentSaved(studentWriteResult.StatusCode);
    }

    private void ClassOnId(DbReadResult<Class> studentResult)
    {
        studentView!.OnClassIdExist(studentResult.StatusCode);
    }
}
