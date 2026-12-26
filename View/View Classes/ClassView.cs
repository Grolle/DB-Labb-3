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


    public override void Awake()
    {
        classViewPage = new();
        classViewPage.OnCancel += Start;
        classViewPage.OnWriteCancel += WriteCancel;
        classViewPage.OnFetchAllClasses += FetchAllClasses;
        classViewPage.OnSortClass += FetchSortedClass;
    }

    public override void Start()
    {
        Console.Clear();
        Draw(pageHeader);
        UserInput();
    }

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

    private void PrintUserChoices()
    {
        Console.WriteLine("1. Print class information.");
        Console.WriteLine("2. Go back to menu.");
    }

    private bool ValidateInput(string input) => input == "1" || input == "2";


    #region  Data handling
    private void FetchAllClasses() => OnRequestAllClasses?.Invoke();

    private void FetchSortedClass(EntitySorting sorting, int classID) => OnRequestSortedClass?.Invoke(sorting, classID);

    public void ServeSortedClass(StudentViewData students) => classViewPage!.SetSortedClass(students);

    public void ServeAllClasses(ClassViewData classes) => classViewPage!.SetClasses(classes);
    #endregion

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
