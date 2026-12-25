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

    public override void Awake()
    {
        courseStartPage = new();
        courseStartPage.OnWriteQuit += WriteCancel;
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

    public override void Start()
    {
        Console.Clear();
        Draw(pageHeader);
        courseStartPage!.Start();
    }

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

    private void RequestActiveCourses()
    {
        OnRequestActiveCourses?.Invoke();
    }

    public void OnActiveCourses(ActiveCourseViewData courses)
    {
        activeCoursesPage?.SetActiveCourses(courses);
    }

    #region Grade page callbacks
    private void CheckCourseID(int courseID)
    {
        OnCheckCourseID?.Invoke(courseID);
    }

    private void CheckStudentID(int studentID)
    {
        OnCheckStudentID?.Invoke(studentID);
    }

    private void CheckStaffID(int staffID)
    {
        OnCheckStaffID?.Invoke(staffID);
    }

    private void SaveGradeStudent(StudentGradeSaveData saveData)
    {
        OnSaveGradeStudent?.Invoke(saveData);
    }

    public void OnCourseIDVerified(bool verified)
    {
        gradeCoursePage?.CourseIDVerified(verified);
    }

    public void OnStudentIDVerified(bool verified)
    {
        gradeCoursePage?.StudentIDVerified(verified);
    }

    public void OnStaffIDVerified(bool verified)
    {
        gradeCoursePage?.StaffIDVerified(verified);
    }

    public void OnGradeSaved(bool success)
    {
        gradeCoursePage?.GradeSaved(success);
    }
    #endregion

    public override void Dispose()
    {
        courseStartPage?.OnWriteQuit -= WriteCancel;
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
