using System;
using Labb_3_Anropa_Databas.DTO.Courses;
using Labb_3_Anropa_Databas.DTO.Student_Data;
using Labb_3_Anropa_Databas.View.Courses;

namespace Labb_3_Anropa_Databas.View;

public class CourseView : AppView
{
    private readonly string pageHeader = "This is the course page maddafakka";

    #region Events
    public Action? OnRequestActiveCourses;
    public Action<int>? OnCheckCourseID;
    public Action<int>? OnCheckStudentID;
    public Action<int>? OnCheckStaffID;
    public Action<StudentGradeSaveData>? OnSaveGradeStudent;
    #endregion

    private CourseStartPage? courseStartPage;
    private ActiveCoursesPage? activeCoursesPage;
    private GradeCoursePage? gradeCoursePage;

    /// <summary>
    /// Creates the course view's subpages and wires their events.
    /// </summary>
    public override void Awake()
    {
        courseStartPage = new();
        courseStartPage.UserMenuChoice += StartPageMenuOption;

        activeCoursesPage = new();
        activeCoursesPage.OnCancel += Start;
        activeCoursesPage.OnWriteCancel += WriteCancel;
        activeCoursesPage.OnRequestActiveCourses += RequestActiveCourses;

        gradeCoursePage = new();
        gradeCoursePage.OnCancel += Start;
        gradeCoursePage.OnWriteCancel += WriteCancel;
        gradeCoursePage.OnCheckCourseID += CheckCourseID;
        gradeCoursePage.OnCheckStudentID += CheckStudentID;
        gradeCoursePage.OnCheckStaffID += CheckStaffID;
        gradeCoursePage.OnSaveGradeStudent += SaveGradeStudent;
    }

    /// <summary>
    /// Clears the screen, draws the header and starts the course menu.
    /// </summary>
    public override void Start()
    {
        Console.Clear();
        Draw(pageHeader);
        courseStartPage!.Start();
    }

    /// <summary>
    /// Handles the user's choice in the course menu.
    /// </summary>
    private void StartPageMenuOption(string menuOption)
    {
        switch (menuOption)
        {
            case "1":
                activeCoursesPage!.Start();
                break;
            case "2":
                gradeCoursePage!.Start();
                break;
            case "3":
                OnNewView?.Invoke(Enums.ApplicationView.Start);
                break;
            default:
                throw new FormatException("We do not support more than three menu options over here!");
        }
    }

    /// <summary>
    /// Forwards the request for active courses to the service.
    /// </summary>
    private void RequestActiveCourses()
    {
        OnRequestActiveCourses?.Invoke();
    }

    /// <summary>
    /// Sends active courses to the page that displays them.
    /// </summary>
    public void OnActiveCourses(ActiveCourseViewData courses)
    {
        activeCoursesPage?.SetActiveCourses(courses);
    }

    #region Grade page callbacks
    /// <summary>
    /// Forwards a course check to the service.
    /// </summary>
    private void CheckCourseID(int courseID)
    {
        OnCheckCourseID?.Invoke(courseID);
    }

    /// <summary>
    /// Forwards a student check to the service.
    /// </summary>
    private void CheckStudentID(int studentID)
    {
        OnCheckStudentID?.Invoke(studentID);
    }

    /// <summary>
    /// Forwards a staff check to the service.
    /// </summary>
    private void CheckStaffID(int staffID)
    {
        OnCheckStaffID?.Invoke(staffID);
    }

    /// <summary>
    /// Forwards grade data to the service for saving.
    /// </summary>
    private void SaveGradeStudent(StudentGradeSaveData saveData)
    {
        OnSaveGradeStudent?.Invoke(saveData);
    }

    /// <summary>
    /// Sends the result of the course check to the grade page.
    /// </summary>
    public void OnCourseIDVerified(bool verified)
    {
        gradeCoursePage?.CourseIDVerified(verified);
    }

    /// <summary>
    /// Sends the result of the student check to the grade page.
    /// </summary>
    public void OnStudentIDVerified(bool verified)
    {
        gradeCoursePage?.StudentIDVerified(verified);
    }

    /// <summary>
    /// Sends the result of the staff check to the grade page.
    /// </summary>
    public void OnStaffIDVerified(bool verified)
    {
        gradeCoursePage?.StaffIDVerified(verified);
    }

    /// <summary>
    /// Sends the result of the grade save to the grade page.
    /// </summary>
    public void OnGradeSaved(bool success)
    {
        gradeCoursePage?.GradeSaved(success);
    }
    #endregion

    /// <summary>
    /// Clears the view's events.
    /// </summary>
    public override void Dispose()
    {
        courseStartPage?.UserMenuChoice -= StartPageMenuOption;

        activeCoursesPage?.OnCancel -= Start;
        activeCoursesPage?.OnWriteCancel -= WriteCancel;
        activeCoursesPage?.OnRequestActiveCourses -= RequestActiveCourses;

        gradeCoursePage?.OnCancel -= Start;
        gradeCoursePage?.OnWriteCancel -= WriteCancel;
        gradeCoursePage?.OnCheckCourseID -= CheckCourseID;
        gradeCoursePage?.OnCheckStudentID -= CheckStudentID;
        gradeCoursePage?.OnCheckStaffID -= CheckStaffID;
        gradeCoursePage?.OnSaveGradeStudent -= SaveGradeStudent;

        OnRequestActiveCourses = null;
        OnCheckCourseID = null;
        OnCheckStudentID = null;
        OnCheckStaffID = null;
        OnSaveGradeStudent = null;
    }
}
