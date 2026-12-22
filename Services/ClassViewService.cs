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
                CheckClassIdEligibility(inputTL);
                break;
            case ClassViewState.SortByName:
                SortByNameInput(inputTL);
                break;
            case ClassViewState.SortByDesc:
                SortByDescInput(inputTL);
                break;
        }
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
        internalState = ClassViewState.ChooseClass;
        WriteText(prompts[0], true);
        if (showListOfClass && !string.IsNullOrEmpty(classes))
        {
            WriteText(classes, false);
        }
        WriteCancel();
        WriteQuit();
        inputHandler.ListenForInput();
    }

    private void ShowSortByName()
    {
        internalState = ClassViewState.SortByName;
        WriteText(prompts[1], true);
        WriteCancel();
        WriteQuit();
        inputHandler.ListenForInput();
    }

    private void ShowSortDesc()
    {
        internalState = ClassViewState.SortByDesc;
        WriteText(prompts[2], true);
        WriteCancel();
        WriteQuit();
        inputHandler.ListenForInput();
    }

    #endregion

    #region User Input Handling
    private void CheckClassIdEligibility(string input)
    {
        if (int.TryParse(input, out int id))
        {
            classID = id;
            WriteText("Loading class...", true);
            var classOnIDQuery = QueryBuilder.QueryClassOnID(id);
            OnStateDataUpdate?.Invoke(new DbDbReadRequest<Class>
            {
                OnDbResult = req => ClassRetrievedOnID((DbReadResult<Class>)req),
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
        WriteText("Loading classes...", true);
        var queryFunc = QueryBuilder.QueryClassesOrdered();
        OnStateDataUpdate?.Invoke(new DbDbReadRequest<Class>
        {
            OnDbResult = qr => AllClasses((DbReadResult<Class>)qr),
            QueryFunc = queryFunc,
        });
    }
    private void FetchStudents()
    {
        WriteText("Loading students...", true);
        var query = QueryBuilder.QueryStudentsByClassOrderByName(classID, sortByDesc, sortFirstName);
        OnStateDataUpdate?.Invoke(new DbDbReadRequest<Student>
        {
            OnDbResult = s => Students((DbReadResult<Student>)s),
            QueryFunc = query
        });
    }
    #endregion

    #region DB callback
    private void Students(DbReadResult<Student> studentResult)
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
            internalState = ClassViewState.Entry;
            ShowEntry();
            WriteText("No students found in this class.", false);
            WriteQuit();
            inputHandler.ListenForInput();
        }
    }

    private void AllClasses(DbReadResult<Class> allClasses)
    {
        if (allClasses.StatusCode == StatusCode.Failed)
        {
            internalState = ClassViewState.Entry;
            ShowEntry();
            WriteText("Failed to retrieve classes", false);
            WriteQuit();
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

    private void ClassRetrievedOnID(DbReadResult<Class> readRequest)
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
