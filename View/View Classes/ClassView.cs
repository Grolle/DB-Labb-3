using System;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.View.View_Classes;

namespace Labb_3_Anropa_Databas.View;

public class ClassView : AppView
{

    private readonly string pageHeader = "This is the class page maddafakka";
    private ClassViewPage? classViewPage;


    public override void Awake()
    {
        classViewPage = new();
        classViewPage.OnWriteCancel += WriteCancel;
        classViewPage.OnFetchAllClasses += FetchAllClasses;
        classViewPage.OnSortClass += FetchSortedClass;
    }

    public override void Start()
    {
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
            else OnQuitView?.Invoke();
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

    private void FetchAllClasses()
    {

    }

    private void FetchSortedClass(EntitySorting sorting, int classID)
    {

    }
    public override void Dispose()
    {
        OnQuitView = null;
        classViewPage!.OnWriteCancel -= WriteCancel;
        classViewPage!.OnFetchAllClasses -= FetchAllClasses;
        classViewPage!.OnSortClass -= FetchSortedClass;
    }
}
