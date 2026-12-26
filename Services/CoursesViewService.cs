using System.Security.Cryptography.X509Certificates;
using Labb_3_Anropa_Databas.Data;
using Labb_3_Anropa_Databas.DTO.Courses;
using Labb_3_Anropa_Databas.DTO.Student_Data;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.Models;
using Labb_3_Anropa_Databas.View;

namespace Labb_3_Anropa_Databas.Services;

public class CoursesViewService : ViewService
{
    private CourseView? courseView;

    /// <summary>
    /// Wires the course view's events to the service.
    /// </summary>
    public override void ServeView(AppView view)
    {
        if (view is not CourseView) throw new ArgumentException("Wrong view buddeh");

        courseView = view as CourseView;
        courseView!.OnRequestActiveCourses += RequestActiveCourses;
        courseView!.OnCheckCourseID += CheckCourseID;
        courseView!.OnCheckStudentID += CheckStudentID;
        courseView!.OnCheckStaffID += CheckStaffID;
        courseView!.OnSaveGradeStudent += GradeStudent;
        courseView!.OnNewView += OnNewView;
    }

    /// <summary>
    /// Requests that active courses be fetched.
    /// </summary>
    private void RequestActiveCourses()
    {
        var query = QueryBuilder.QueryActiveCourses();
        OnStateDataUpdate?.Invoke(new DbReadRequest<Course>
        {
            OnDbResult = c => ActiveCourses((DbReadResult<Course>)c),
            QueryFunc = query,
        });
    }

    /// <summary>
    /// Builds the active course list and sends it to the course view.
    /// </summary>
    private void ActiveCourses(DbReadResult<Course> dbReadResult)
    {
        List<ActiveCourseData> courseData = [];
        if (dbReadResult.StatusCode == StatusCode.Success)
        {
            foreach (var c in dbReadResult.ResultList)
            {
                ActiveCourseData data = new()
                {
                    ID = c.Id,
                    Name = c.Name
                };
                courseData.Add(data);
            }

        }

        ActiveCourseViewData viewData = new()
        {
            StatusCode = dbReadResult.StatusCode,
            Courses = courseData
        };
        courseView!.OnActiveCourses(viewData);
    }

    #region Verification
    /// <summary>
    /// Checks whether a course with the specified ID exists.
    /// </summary>
    private void CheckCourseID(int id)
    {
        var query = QueryBuilder.QueryCourseOnID(id);
        OnStateDataUpdate?.Invoke(new DbReadRequest<Course>
        {
            OnDbResult = c => CourseIDChecked((DbReadResult<Course>)c),
            QueryFunc = query,
        });
    }

    /// <summary>
    /// Checks whether a student with the specified ID exists.
    /// </summary>
    private void CheckStudentID(int id)
    {
        var query = QueryBuilder.QueryStudentOnID(id);
        OnStateDataUpdate?.Invoke(new DbReadRequest<Student>
        {
            OnDbResult = s => StudentIDChecked((DbReadResult<Student>)s),
            QueryFunc = query,
        });
    }

    /// <summary>
    /// Checks whether a staff member with the specified ID exists.
    /// </summary>
    private void CheckStaffID(int id)
    {
        var query = QueryBuilder.QueryStaffOnID(id);
        OnStateDataUpdate?.Invoke(new DbReadRequest<Staff>
        {
            OnDbResult = s => StaffIDChecked((DbReadResult<Staff>)s),
            QueryFunc = query,
        });
    }

    /// <summary>
    /// Sends the result of the course check to the course view.
    /// </summary>
    private void CourseIDChecked(DbReadResult<Course> dbReadResult) => courseView!.OnCourseIDVerified(dbReadResult.StatusCode == StatusCode.Success);

    /// <summary>
    /// Sends the result of the student check to the course view.
    /// </summary>
    private void StudentIDChecked(DbReadResult<Student> dbReadResult) => courseView!.OnStudentIDVerified(dbReadResult.StatusCode == StatusCode.Success);

    /// <summary>
    /// Sends the result of the staff check to the course view.
    /// </summary>
    private void StaffIDChecked(DbReadResult<Staff> dbReadResult) => courseView!.OnStaffIDVerified(dbReadResult.StatusCode == StatusCode.Success);
    #endregion

    #region Grading
    /// <summary>
    /// Starts grading by looking up the student's course link.
    /// </summary>
    private void GradeStudent(StudentGradeSaveData data)
    {
        var query = QueryBuilder.QueryStudentsCourseOnStudentAndCourse(data.StudentID, data.CoursesID);
        OnStateDataUpdate?.Invoke(new DbReadRequest<StudentsCourse>
        {
            OnDbResult = sc => FindStudentToGrade((DbReadResult<StudentsCourse>)sc, data),
            QueryFunc = query,
        });
    }

    /// <summary>
    /// Continues grading once the student's course link has been found.
    /// </summary>
    private void FindStudentToGrade(DbReadResult<StudentsCourse> dbReadResult, StudentGradeSaveData gradeData)
    {
        if (dbReadResult.StatusCode != StatusCode.Success)
        {
            courseView!.OnGradeSaved(false);
            return;
        }

        StudentsCourse studentsCourse = dbReadResult.ResultList[0];
        var query = QueryBuilder.QueryGradeValueByGrade(gradeData.Grade);
        OnStateDataUpdate?.Invoke(new DbReadRequest<GradeValue>
        {
            OnDbResult = gv => GradeValueFound((DbReadResult<GradeValue>)gv, gradeData, studentsCourse),
            QueryFunc = query,
        });
    }

    /// <summary>
    /// Continues grading once the grade value has been found.
    /// </summary>
    private void GradeValueFound(DbReadResult<GradeValue> dbReadResult, StudentGradeSaveData gradeData, StudentsCourse studentsCourse)
    {
        if (dbReadResult.StatusCode != StatusCode.Success)
        {
            courseView!.OnGradeSaved(false);
            return;
        }

        GradeValue gradeValue = dbReadResult.ResultList[0];
        var query = QueryBuilder.QueryGradeOnStudentsCourseID(studentsCourse.Id);
        OnStateDataUpdate?.Invoke(new DbReadRequest<Grade>
        {
            OnDbResult = g => SaveGrade((DbReadResult<Grade>)g, gradeData, studentsCourse, gradeValue),
            QueryFunc = query,
        });
    }

    /// <summary>
    /// Creates or updates the grade for the student's course.
    /// </summary>
    private void SaveGrade(DbReadResult<Grade> dbReadResult, StudentGradeSaveData gradeData, StudentsCourse studentsCourse, GradeValue gradeValue)
    {
        bool gradeExists = dbReadResult.StatusCode == StatusCode.Success;

        Grade grade = new()
        {
            StudentsCoursesId = studentsCourse.Id,
            StaffId = gradeData.StaffID,
            GradeValueId = gradeValue.Id,
            GradeDate = DateOnly.FromDateTime(gradeData.GradeDate),
        };

        if (gradeExists)
            grade.Id = dbReadResult.ResultList[0].Id;

        OnStateDataUpdate?.Invoke(new DbWriteRequest<Grade>
        {
            Data = grade,
            InteractionType = gradeExists ? DBInteractionType.Update : DBInteractionType.Create,
            OnDbResult = wr => GradeSaved((DbWriteResult)wr),
        });
    }

    /// <summary>
    /// Sends the result of the grade save to the course view.
    /// </summary>
    private void GradeSaved(DbWriteResult dbWriteResult)
    {
        courseView!.OnGradeSaved(dbWriteResult.StatusCode == StatusCode.Success);
    }
    #endregion
}
