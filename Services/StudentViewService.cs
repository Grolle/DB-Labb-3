using System.Runtime.InteropServices;
using System.Text;
using Labb_3_Anropa_Databas.Controllers;
using Labb_3_Anropa_Databas.Data;
using Labb_3_Anropa_Databas.DTO;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.Models;

namespace Labb_3_Anropa_Databas.Services;

public class StudentViewService(InputHandler inputHandler) : ViewService(inputHandler)
{
    private enum StudentViewState
    {
        Entry,
        SortOnName,
        OrderBy,
        AddStudent,
        ConfirmAddStudent,
    }
    private StudentViewState internalState = StudentViewState.Entry;
    private Student student = new();
    private int step = 0;
    private readonly string[] creationPrompts =
    [
        "Please type in first name:",
        "Please type in last name:",
        "Please type in identity nr:",
        "Please type in class ID:"
    ];

    #region Page Output
    private readonly string entryPageInstructions = string.Join(Environment.NewLine,
    "Menu Options",
    "1. Show Students",
    "2. Add Student");
    private readonly string orderByInstructions = string.Join(Environment.NewLine,
    "Menu Options",
    "1. Order by first name",
    "2. Order by last name");
    private readonly string orderDescInstructions = string.Join(Environment.NewLine,
    "Menu Options",
    "1. Order by ascending",
    "2. Order by descending");
    #endregion

    private bool sortOnFirstName;
    private bool orderByDesc;

    public override void Init()
    {
        internalState = StudentViewState.Entry;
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
            if (internalState == StudentViewState.AddStudent)
                ResetAddStudent();

            internalState = StudentViewState.Entry;
            ShowEntry();
            WriteQuit();
            inputHandler.ListenForInput();
            return;
        }

        switch (internalState)
        {
            case StudentViewState.Entry:
                EntryInput(inputTL);
                break;
            case StudentViewState.SortOnName:
                SortOnName(inputTL);
                break;
            case StudentViewState.OrderBy:
                OrderBy(inputTL);
                break;
            case StudentViewState.AddStudent:
                AddStudent(inputTL);
                break;
            case StudentViewState.ConfirmAddStudent:
                ConfirmAddStudent(inputTL);
                break;
        }

        WriteQuit();
        inputHandler.ListenForInput();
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
            internalState = StudentViewState.SortOnName;
            WriteText(orderByInstructions, true);
            WriteCancel();
            WriteQuit();
            inputHandler.ListenForInput();
        }
        else if (input == "2")
        {
            internalState = StudentViewState.AddStudent;
            WriteText(creationPrompts[0], true);
            WriteCancel();
            WriteQuit();
            inputHandler.ListenForInput();
        }
        else
        {
            ShowEntry();
            WriteQuit();
            inputHandler.ListenForInput();
        }
    }
    #endregion

    #region Display Functions
    private void SortOnName(string input)
    {
        if (input == "1" || input == "2")
        {
            sortOnFirstName = input == "1";
            internalState = StudentViewState.OrderBy;
            WriteText(orderDescInstructions, true);
            WriteCancel();
        }
        else
        {
            WriteText(orderByInstructions, true);
            WriteCancel();
        }
    }

    private void OrderBy(string input)
    {
        if (input == "1" || input == "2")
        {
            orderByDesc = input == "2"; // 2 = Descending
            FetchStudentData();
        }
        else
        {
            WriteText(orderDescInstructions, true);
            WriteCancel();
        }
    }

    private void FetchStudentData()
    {
        WriteText("Loading students...", true);

        var query = QueryBuilder.QuerySortStudentName(orderByDesc, sortOnFirstName);
        OnStateDataUpdate?.Invoke(new ReadRequest<Student>
        {
            OnDbResult = OutputQuery,
            QueryFunc = query
        });
    }

    private void OutputQuery(QueryResult queryResult)
    {
        var readResult = queryResult as ReadResult<Student> ?? throw new NullReferenceException("ReadList is null!");
        var studentList = readResult.ResultList;

        if (studentList.Count == 0)
        {
            WriteText("No students found.", true);
        }
        else
        {
            StringBuilder sb = new();
            int index = 1;
            foreach (var student in studentList)
            {
                sb.AppendLine($"{index++}. First Name: {student.FirstName}, Last Name: {student.LastName}, Identity Nr: {student.IdentityNr}");
            }
            WriteText(sb.ToString(), true);
        }

        WriteCancel();
        WriteQuit();
    }
    #endregion

    #region Adding Student
    private void AddStudent(string input)
    {
        switch (step)
        {
            case 0:
                student.FirstName = input;
                break;
            case 1:
                student.LastName = input;
                break;
            case 2:
                if (input.Length < 10 || input.Length > 13) //we could have an actual check here to determine wether it follow xxxxxxxx-xxxx format but it's not within scope.  
                {
                    WriteText($"Invalid Identity number, has to be between in correct format! {creationPrompts[3]}", true);
                    WriteCancel();
                    inputHandler.ListenForInput();
                    return;
                }
                student.IdentityNr = input;
                break;
            case 3:
                if (!int.TryParse(input, out int classId))
                {
                    WriteText($"Invalid number! {creationPrompts[3]}", true);
                    WriteCancel();
                    inputHandler.ListenForInput();
                    return;
                }
                student.ClassId = classId;
                break;
        }

        step++;

        if (step < creationPrompts.Length)
        {
            WriteText(creationPrompts[step], true);
            WriteCancel();
        }
        else
        {
            internalState = StudentViewState.ConfirmAddStudent;
            ShowConfirmation();
        }
    }

    private void ConfirmAddStudent(string input)
    {
        if (input == "y")
        {
            OnStateDataUpdate?.Invoke(new WriteRequest<Student>
            {
                OnDbResult = wr => StudentAdded((WriteResult)wr), //cast to write result in lambda instead of StudentAdded, neat lil trick but can crash program if WR isn't sent back.
                Data = student,
                InteractionType = DBInteractionType.Create
            });
            ResetAddStudent();
            //update view with db saving graphics.
        }
        else if (input == "n")
        {
            ResetAddStudent();
            internalState = StudentViewState.Entry;
            ShowEntry();
        }
        else
        {
            ShowConfirmation();
        }
    }

    private void StudentAdded(WriteResult studentWriteResult)
    {
        internalState = StudentViewState.Entry;

        if (studentWriteResult.AffectedRows > 0)
            WriteText("Student saved!\n\n" + entryPageInstructions, true);
        else
            WriteText("Student could not be saved! \n\n" + entryPageInstructions, true);
    }

    private void ShowConfirmation()
    {
        string summary = string.Join(Environment.NewLine,
            $"First Name: {student.FirstName}",
            $"Last Name: {student.LastName}",
            $"Identity Number: {student.IdentityNr}",
            $"ClassID: {student.ClassId}",
            "",
            "Save Student? (y/n)");

        WriteText(summary, true);
        WriteCancel();
    }

    #endregion'

    private void ResetAddStudent()
    {
        student = new Student();
        step = 0;
    }
}
