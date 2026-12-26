using Labb_3_Anropa_Databas.DTO;
using Labb_3_Anropa_Databas.DTO.Student_Data;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.View.Student;
using Labb_3_Anropa_Databas.View.ViewStudent;
using static Labb_3_Anropa_Databas.View.StudentViewPage;

namespace Labb_3_Anropa_Databas.View;

public class StudentView : AppView
{
    private enum PageViewState
    {
        StudentData,
        SaveStudentConfirmation,
        ConfirmClassID,
    }

    private readonly string pageHeader = "This is the student page maddafakka";

    #region Events
    public Action<EntitySorting>? OnFetchAllStudents;
    public Action<StudentSaveData>? OnAddStudent;
    public Action<int>? OnCheckClassID;
    #endregion

    #region Pages
    private StudentStartPage? studentStartPage;
    private StudentCreationPage? createStudentPage;
    private StudentViewPage? studentsPage;
    #endregion

    private PageViewState currentViewDataState;

    public override void Awake()
    {
        #region start page
        studentStartPage = new();
        studentStartPage.OnWriteQuit += WriteQuit;
        studentStartPage.UserMenuChoice += StartPageMenuOption;
        #endregion

        #region student page
        studentsPage = new();
        studentsPage.OnCancel += Start;
        studentsPage.OnWriteCancel += WriteCancel;
        studentsPage.OnFetchStudents += FetchStudents;
        #endregion

        #region create page
        createStudentPage = new();
        createStudentPage.OnWriteCancel += WriteCancel;
        createStudentPage.OnCancel += PageCancel;
        createStudentPage.CheckClassId += CheckClassID;
        createStudentPage.SaveStudent += SaveStudent;
        #endregion
    }

    public override void Start()
    {
        Console.Clear();
        Draw(pageHeader);
        studentStartPage!.Start();
    }

    #region Start page callbacks
    private void StartPageMenuOption(string menuOption)
    {
        switch (menuOption)
        {
            case "1":
                studentsPage?.Start();
                break;
            case "2":
                createStudentPage?.Start();
                break;
            case "3":
                OnNewView?.Invoke(Enums.ApplicationView.Start);
                break;
            default:
                throw new FormatException("We do not support more than two menu options over here!");
        }
    }
    #endregion

    #region Create page callbacks
    private void CheckClassID(int id)
    {
        currentViewDataState = PageViewState.ConfirmClassID;
        OnCheckClassID?.Invoke(id);
    }

    private void PageCancel()
    {
        Start();
    }

    private void SaveStudent(StudentSaveData student)
    {
        currentViewDataState = PageViewState.SaveStudentConfirmation;
        Console.Clear();
        WriteToDB();
        OnAddStudent?.Invoke(student);
    }
    #endregion

    #region Student page callbacks
    private void ConfirmClassID(bool confirm)
    {
        createStudentPage?.ClassIdIsValid(confirm);
    }

    private void FetchStudents(EntitySorting studentSorting)
    {
        currentViewDataState = PageViewState.StudentData;
        Console.Clear();
        WriteToDB();
        OnFetchAllStudents?.Invoke(studentSorting);
    }
    #endregion

    #region Backend callsbacks
    public void AllStudents(StudentClassViewData students) => studentsPage!.DisplayStudents(students);
    public void StudentSaved(StatusCode statusCode) => createStudentPage!.StudentAdded(statusCode == StatusCode.Success);
    public void OnApplicationViewData(ApplicationViewData applicationViewData)
    {
        switch (currentViewDataState)
        {
            case PageViewState.SaveStudentConfirmation:
                createStudentPage?.StudentAdded(applicationViewData.StatusCode == StatusCode.Success);
                break;
            case PageViewState.StudentData:
                studentsPage?.DisplayStudents((StudentClassViewData)applicationViewData);
                break;
            default:
                throw new NotSupportedException($"{currentViewDataState} currently not supported, please update.");
        }
    }

    public void OnClassIdExist(StatusCode statusCode)
    {
        createStudentPage!.ClassIdIsValid(statusCode == StatusCode.Success);
    }
    #endregion

    //clear out the events
    public override void Dispose()
    {
        studentStartPage?.OnWriteQuit -= WriteQuit;
        studentStartPage?.UserMenuChoice -= StartPageMenuOption;

        studentsPage?.OnCancel -= Start;
        studentsPage?.OnWriteCancel -= WriteCancel;
        studentsPage?.OnFetchStudents -= FetchStudents;

        createStudentPage?.OnWriteCancel -= WriteCancel;
        createStudentPage?.OnCancel -= PageCancel;
        createStudentPage?.CheckClassId -= CheckClassID;
        createStudentPage?.SaveStudent -= SaveStudent;

        OnFetchAllStudents = null;
        OnAddStudent = null;
        OnCheckClassID = null;
    }

}
