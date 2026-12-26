using System;
using Labb_3_Anropa_Databas.DTO.EduClasses.Get;
using Labb_3_Anropa_Databas.DTO.Student_Data;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.View.View_Classes;

namespace Labb_3_Anropa_Databas.View;

public class ClassView : AppView
{

    #region Events
    public Action? OnRequestAllClasses;
    public Action<EntitySorting, int>? OnRequestSortedClass;
    #endregion


    private readonly string pageHeader = "This is the class page maddafakka";
    private ClassViewPage? classViewPage;


    /// <summary>
    /// Creates the class view's subpage and wires its events.
    /// </summary>
    public override void Awake()
    {
        classViewPage = new();
        classViewPage.OnCancel += Start;
        classViewPage.OnWriteCancel += WriteCancel;
        classViewPage.OnFetchAllClasses += FetchAllClasses;
        classViewPage.OnSortClass += FetchSortedClass;
    }

    /// <summary>
    /// Clears the screen, draws the header and shows the class menu.
    /// </summary>
    public override void Start()
    {
        Console.Clear();
        Draw(pageHeader);
        UserInput();
    }

    /// <summary>
    /// Reads the user's menu choice and starts the class list or goes back.
    /// </summary>
    private void UserInput()
    {
        PrintUserChoices();
        string input = Console.ReadLine() ?? "";
        string inputTL = input.Trim().ToLower();
        var validated = ValidateInput(inputTL);
        if (validated)
        {
            if (inputTL == "1") classViewPage!.Start();
            else OnNewView?.Invoke(Enums.ApplicationView.Start);
        }
        else
        {
            Console.Clear();
            Start();
        }
    }

    /// <summary>
    /// Prints the class menu choices.
    /// </summary>
    private void PrintUserChoices()
    {
        Console.WriteLine("1. Print class information.");
        Console.WriteLine("2. Go back to menu.");
    }

    /// <summary>
    /// Checks that the menu choice is 1 or 2.
    /// </summary>
    private bool ValidateInput(string input) => input == "1" || input == "2";


    #region  Data handling
    /// <summary>
    /// Forwards the request for all classes to the service.
    /// </summary>
    private void FetchAllClasses() => OnRequestAllClasses?.Invoke();

    /// <summary>
    /// Forwards a request for sorted students in a class.
    /// </summary>
    private void FetchSortedClass(EntitySorting sorting, int classID) => OnRequestSortedClass?.Invoke(sorting, classID);

    /// <summary>
    /// Sends sorted students to the class page.
    /// </summary>
    public void ServeSortedClass(StudentViewData students) => classViewPage!.SetSortedClass(students);

    /// <summary>
    /// Sends the class list to the class page.
    /// </summary>
    public void ServeAllClasses(ClassViewData classes) => classViewPage!.SetClasses(classes);
    #endregion

    /// <summary>
    /// Clears the view's events.
    /// </summary>
    public override void Dispose()
    {
        OnNewView = null;
        OnRequestAllClasses = null;
        OnRequestSortedClass = null;
        classViewPage!.OnCancel -= Start;
        classViewPage!.OnWriteCancel -= WriteCancel;
        classViewPage!.OnFetchAllClasses -= FetchAllClasses;
        classViewPage!.OnSortClass -= FetchSortedClass;
    }
}
