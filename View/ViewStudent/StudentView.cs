using Labb_3_Anropa_Databas.DTO;
using Labb_3_Anropa_Databas.DTO.Student_Data;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.View.Student;
using Labb_3_Anropa_Databas.View.ViewStudent;
using static Labb_3_Anropa_Databas.View.StudentPage;

namespace Labb_3_Anropa_Databas.View;

public class StudentView : AppView
{
    private enum PageViewData
    {
        StudentData,
        SaveStudentConfirmation
    }
    private readonly string pageHeader = "This is the student page maddafakka";
    public Action<int>? OnFetchStudentOnId;
    public Action<StudentSorting>? OnFetchAllStudents;
    public Action<StudentSaveData>? OnAddStudent;
    public Action<int, Action<bool>>? OnCheckClassID;

    #region Pages
    private StudentStartPage? studentStartPage;
    private StudentCreationPage? createStudentPage;
    private StudentPage? studentsPage;
    #endregion

    private PageViewData currentViewDataState;
    public override void Awake()
    {
        #region start page
        studentStartPage = new();
        studentStartPage.OnWriteQuit += WriteQuit;
        studentStartPage.UserMenuChoice += StartPageMenuOption;
        #endregion

        #region student page
        studentsPage = new();
        studentsPage.OnWriteCancel += WriteCancel;
        studentsPage.OnFetchStudents += FetchStudents;
        #endregion

        #region create page
        createStudentPage = new();
        createStudentPage.OnWriteCancel += WriteCancel;
        createStudentPage.OnCancel += CreationPageCancel;
        createStudentPage.CheckClassId += CheckClassID;
        createStudentPage.SaveStudent += SaveStudent;
        #endregion

        
    }

    public override void Start()
    {
        Draw(pageHeader);
    }

    public override void Clear()
    {
        Console.Clear();
        Draw(pageHeader);
    }

    #region Start page callbacks
    private static void StartPageMenuOption(string menuOption)
    {
        switch (menuOption)
        {
            case "1":
                break;
            case "2":
                break;
            default:
                throw new FormatException("We do not support more than two menu options over here!");
        }
    }
    #endregion

    #region Create page callbacks
    private void CheckClassID(int id)
    {
        
    }

    private void CreationPageCancel()
    {
        
    }

    private void SaveStudent(StudentSaveData student)
    {
        currentViewDataState = PageViewData.SaveStudentConfirmation;
        Console.Clear();
        WriteToDB();
        OnAddStudent?.Invoke(student);
    }
    #endregion

    #region Student page callbacks
    private void FetchStudents(StudentSorting studentSorting)
    {
        
    }
    #endregion

    #region Backend callsbacks
    public void OnApplicationViewData(ApplicationViewData applicationViewData)
    {
        switch (currentViewDataState)
        {
            case PageViewData.SaveStudentConfirmation:
                break;
            case PageViewData.StudentData:
                break;
            default:
                throw new NotSupportedException($"{currentViewDataState} currently not supported, please update.");
        }
    }

    public void OnClassIdExist(bool exist)
    {
        createStudentPage!.ClassIdIsValid(exist);
    }
    #endregion

    public override void Dispose()
    {
        studentStartPage?.UserMenuChoice -= StartPageMenuOption;
    }

}
