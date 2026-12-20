using System.Text;
using Labb_3_Anropa_Databas.Controllers;
using Labb_3_Anropa_Databas.Data;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.Models;
using Microsoft.Identity.Client;

namespace Labb_3_Anropa_Databas.Services;

public class ClassViewService(InputHandler inputHandler) : ViewService(inputHandler)
{

    private enum ClassViewState
    {
        Entry,
        ChooseClass,
        SortByName,
        SortByDesc,
    }

    private string entryPageInstructions = string.Join(Environment.NewLine,
        "1. Display All Classes.",
        "2. Show One Class."
    );

    private string[] prompts = [
        "Please type in class ID of class you want to see details of.",
        string.Join(Environment.NewLine,
        "1. Order class after student first name.",
        "2. Order class after student last name."),
        string.Join(Environment.NewLine,
        "1. Order by ascending.",
        "2. Order by descending."
        ),
    ];

    private int classID;
    private string? classes;
    private bool sortFirstName;
    private bool sortByDesc;
    private ClassViewState internalState = ClassViewState.Entry;

    public override void Init()
    {
        internalState = ClassViewState.Entry;
        ShowEntry();
        WriteQuit();
        inputHandler.ListenForInput();
    }

    protected override void OnViewInput(string input)
    {
        string inputTL = input.Trim().ToLower();

        if (inputTL == "q")
        {
            OnNewView?.Invoke(ApplicationView.Start);
            return;
        }

        if (inputTL == "c")
        {
            internalState = ClassViewState.Entry;
            ShowEntry();
            WriteQuit();
            inputHandler.ListenForInput();
            return;
        }

        switch (internalState)
        {
            case ClassViewState.Entry:
                EntryInput(inputTL);
                break;
            case ClassViewState.ChooseClass:
                CheckClassIdEligibility(input);
                break;
            case ClassViewState.SortByName:
                SortByNameInput(input);
                break;
            case ClassViewState.SortByDesc:
                SortByDescInput(input);
                break;
        }
        WriteQuit();
    }

    #region Entry
    private void ShowEntry()
    {
        WriteText(entryPageInstructions, true);
    }
    private void EntryInput(string input)
    {
        if (input == "1")
        {
            internalState = ClassViewState.ChooseClass;
            FetchAllClasses();
            //Update view with db loading.
        }
        else if (input == "2")
        {
            ShowChooseClass(false);
        }
        else
        {
            ShowEntry();
            WriteQuit();
            inputHandler.ListenForInput();
        }
    }
    #endregion

    #region User Choise
    private void ShowChooseClass(bool showListOfClass)
    {
        WriteText(prompts[0], true);
        if (showListOfClass && !string.IsNullOrEmpty(classes))
        {
            WriteText("\n\n\n\n", false);
            WriteText(classes, false);
        }
        inputHandler.ListenForInput();
        internalState = ClassViewState.ChooseClass;
        WriteCancel();
    }

    private void ShowSortByName()
    {
        WriteText(prompts[1], true);
        inputHandler.ListenForInput();
        internalState = ClassViewState.SortByName;
        WriteCancel();
    }

    private void ShowSortDesc()
    {
        WriteText(prompts[2], true);
        inputHandler.ListenForInput();
        internalState = ClassViewState.SortByDesc;
        WriteCancel();
    }

    #endregion

    #region User Input Handling
    private void CheckClassIdEligibility(string input)
    {
        if (int.TryParse(input, out int id))
        {
            classID = id;
            var classOnIDQuery = QueryBuilder.QueryClassOnID(id);
            OnStateDataUpdate?.Invoke(new ReadRequest<Class>
            {
                OnDbResult = req => ClassRetrievedOnID((ReadResult<Class>)req),
                QueryFunc = classOnIDQuery
            });
        }
        else
        {
            ShowChooseClass(true);
        }
    }
    private void SortByNameInput(string input)
    {
        if (input == "1" || input == "2")
        {
            sortFirstName = input == "1";
            ShowSortDesc();
        }
        else
        {
            ShowSortByName();
        }
    }
    private void SortByDescInput(string input)
    {
        if (input == "1" || input == "2")
        {
            sortByDesc = input == "2";
            //show db load...
            FetchStudents();
        }
        else
        {
            ShowSortDesc();
        }
    }

    private void ShowAllStudentsInClass(string students)
    {
        WriteText(students, true);
        WriteCancel();
        WriteQuit();
        inputHandler.ListenForInput();
    }
    #endregion

    #region Fetch DB Data
    private void FetchAllClasses()
    {
        var queryFunc = QueryBuilder.QueryClassesOrdered();
        OnStateDataUpdate?.Invoke(new ReadRequest<Class>
        {
            OnDbResult = qr => AllClasses((ReadResult<Class>)qr),
            QueryFunc = queryFunc,
        });
    }
    private void FetchStudents()
    {
        var query = QueryBuilder.QueryStudentsByClassOrderByName(classID, sortByDesc, sortFirstName);
        OnStateDataUpdate?.Invoke(new ReadRequest<Student>
        {
            OnDbResult = s => Students((ReadResult<Student>)s),
            QueryFunc = query
        });
    }
    #endregion

    #region DB callback
    private void Students(ReadResult<Student> studentResult)
    {
        if (studentResult.StatusCode == StatusCode.Success)
        {
            var sb = new StringBuilder();
            foreach (var s in studentResult.ResultList)
            {
                sb.AppendLine($"First Name {s.FirstName}, Last Name {s.LastName}, Identity Nr {s.IdentityNr}");
            }

            string students = sb.ToString();
            ShowAllStudentsInClass(students);
        }
        else
        {
            ShowEntry();
            WriteText("Failed to retrieve students", false);
            inputHandler.ListenForInput();
        }
    }

    private void AllClasses(ReadResult<Class> allClasses)
    {
        if (allClasses.StatusCode == StatusCode.Failed)
        {
            ShowEntry();
            WriteText("Failed to retrieve classes", false);
            inputHandler.ListenForInput();
            return;
        }

        StringBuilder sbClasses = new();
        foreach (var c in allClasses.ResultList)
        {
            sbClasses.AppendLine($"Class ID {c.Id}, Class Name {c.Name}");
        }

        classes = sbClasses.ToString();

        ShowChooseClass(true);
    }

    private void ClassRetrievedOnID(ReadResult<Class> readRequest)
    {
        if (readRequest.StatusCode == StatusCode.Success)
        {
            ShowSortByName();
        }
        else
        {
            ShowChooseClass(true);
        }
    }
    #endregion

}
