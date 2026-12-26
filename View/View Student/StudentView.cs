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

    /// <summary>
    /// Creates the student view's subpages and wires their events.
    /// </summary>
    public override void Awake()
    {
        #region start page
        studentStartPage = new();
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

    /// <summary>
    /// Clears the screen, draws the header and starts the student menu.
    /// </summary>
    public override void Start()
    {
        Console.Clear();
        Draw(pageHeader);
        studentStartPage!.Start();
    }

    #region Start page callbacks
    /// <summary>
    /// Handles the user's choice in the student menu.
    /// </summary>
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
                throw new FormatException("We do not support more than three menu options over here!");
        }
    }
    #endregion

    #region Create page callbacks
    /// <summary>
    /// Forwards a class check to the service.
    /// </summary>
    private void CheckClassID(int id)
    {
        currentViewDataState = PageViewState.ConfirmClassID;
        OnCheckClassID?.Invoke(id);
    }

    /// <summary>
    /// Cancels the creation page and returns to the student menu.
    /// </summary>
    private void PageCancel()
    {
        Start();
    }

    /// <summary>
    /// Forwards a new student to the service for saving.
    /// </summary>
    private void SaveStudent(StudentSaveData student)
    {
        currentViewDataState = PageViewState.SaveStudentConfirmation;
        Console.Clear();
        WriteToDB();
        OnAddStudent?.Invoke(student);
    }
    #endregion

    #region Student page callbacks
    /// <summary>
    /// Sends the result of the class check to the creation page.
    /// </summary>
    private void ConfirmClassID(bool confirm)
    {
        createStudentPage?.ClassIdIsValid(confirm);
    }

    /// <summary>
    /// Forwards a request for students with the specified sorting.
    /// </summary>
    private void FetchStudents(EntitySorting studentSorting)
    {
        currentViewDataState = PageViewState.StudentData;
        Console.Clear();
        WriteToDB();
        OnFetchAllStudents?.Invoke(studentSorting);
    }
    #endregion

    #region Backend callsbacks
    /// <summary>
    /// Sends the student list to the student page.
    /// </summary>
    public void AllStudents(StudentClassViewData students) => studentsPage!.DisplayStudents(students);

    /// <summary>
    /// Sends the result of the student save to the creation page.
    /// </summary>
    public void StudentSaved(StatusCode statusCode) => createStudentPage!.StudentAdded(statusCode == StatusCode.Success);

    /// <summary>
    /// Handles generic view results based on the current view state.
    /// </summary>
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

    /// <summary>
    /// Sends the result of the class check to the creation page.
    /// </summary>
    public void OnClassIdExist(StatusCode statusCode)
    {
        createStudentPage!.ClassIdIsValid(statusCode == StatusCode.Success);
    }
    #endregion

    //clear out the events
    /// <summary>
    /// Clears the view's events.
    /// </summary>
    public override void Dispose()
    {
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
