using System;
using System.Diagnostics;
using System.Text;
using Labb_3_Anropa_Databas.DTO.EduClasses.Get;
using Labb_3_Anropa_Databas.DTO.Student_Data;
using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.View.View_Classes;

public class ClassViewPage
{

    private readonly string startPrompt = "Press any button to print all classes.";
    private readonly string[] classPrompts = [
        "Please type in class ID of class you want to see details of.",
        string.Join(Environment.NewLine,
        "1. Order class after student first name.",
        "2. Order class after student last name."),
        string.Join(Environment.NewLine,
        "1. Order by ascending.",
        "2. Order by descending."
        ),
    ];

    #region Events
    public Action? OnWriteCancel;
    public Action? OnCancel;
    public Action? OnFetchAllClasses;
    public Action<EntitySorting, int>? OnSortClass; //sort type, class id
    #endregion

    private ClassViewData? cachedClassData;

    private int classID;
    private bool sortOnFirstName;
    private bool orderByDesc;

    private int step;

    /// <summary>
    /// Starts the class page, waits for a key press and fetches or displays classes.
    /// </summary>
    public void Start()
    {
        step = 0;
        sortOnFirstName = false;
        orderByDesc = false;
        Console.Clear();
        Console.WriteLine(startPrompt);
        Console.ReadKey();

        if (cachedClassData == null)
            OnFetchAllClasses?.Invoke();
        else
            PrintAllClasses(cachedClassData.ClassList);
    }

    /// <summary>
    /// Shows the current prompt and reads the user's input.
    /// </summary>
    private void PrintOptions()
    {
        Console.WriteLine(classPrompts[step]);
        OnWriteCancel?.Invoke();

        ListenForInput();
    }

    /// <summary>
    /// Reads input and handles cancel, back and step-by-step choices.
    /// </summary>
    private void ListenForInput()
    {
        string userInput = Console.ReadLine() ?? "";
        string inputTL = userInput.Trim().ToLower();

        if (inputTL == "c")
        {
            OnCancel?.Invoke();
            return;
        }
        else if (inputTL == "b" && step == 3)
        {
            Start();
            return;
        }

        if (step < 3)
            BuildStudent(inputTL);
        else
        {
            Console.Clear();
            OnWriteCancel?.Invoke();
            if (step == 3)
                WriteBack();

            ListenForInput();
        }
    }

    /// <summary>
    /// Handles one step in choosing a class and sorting.
    /// </summary>
    private void BuildStudent(string input)
    {
        bool validated;
        switch (step)
        {
            case 0:
                validated = ValidateClasID(input);

                if (validated)
                    classID = int.Parse(input);
                break;
            case 1:
                validated = ValidateInput(input);
                if (validated)
                {
                    sortOnFirstName = input == "1";
                }
                break;
            case 2:
                validated = ValidateInput(input);
                if (validated)
                {
                    orderByDesc = input == "2";
                }
                break;
            default:
                throw new UnreachableException("Filter prompt only has three steps!");
        }

        if (validated)
            step++;

        if (step < classPrompts.Length)
        {
            Console.Clear();
            PrintOptions();
        }
        else
        {
            CallForSortedClass();
        }
    }

    /// <summary>
    /// Checks that the choice is 1 or 2.
    /// </summary>
    private bool ValidateInput(string input) => input == "1" || input == "2";

    /// <summary>
    /// Checks that the class ID exists in the fetched class list.
    /// </summary>
    private bool ValidateClasID(string id)
    {
        if (int.TryParse(id, out int val))
        {
            if (cachedClassData!.ClassList.Any(c => c.ClassID == val))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Prints all classes and continues to the next step.
    /// </summary>
    private void PrintAllClasses(IReadOnlyList<ClassData> classes)
    {
        StringBuilder sb = new();
        foreach (var c in classes)
        {
            sb.AppendLine($"ID : {c.ClassID}, Name : {c.Name}, Teacher : {c.TeacherName}");
        }

        string classOutput = sb.ToString();
        Console.Clear();
        Console.WriteLine(classOutput);
        PrintOptions();
    }

    /// <summary>
    /// Translates the choices into a sorting setting and requests sorted students.
    /// </summary>
    private void CallForSortedClass()
    {
        EntitySorting sorting;

        if (sortOnFirstName && orderByDesc)
            sorting = EntitySorting.FirstName_Desc;
        else if (!sortOnFirstName && orderByDesc)
            sorting = EntitySorting.LastName_Desc;
        else if (sortOnFirstName && !orderByDesc)
            sorting = EntitySorting.FirstName_Asc;
        else
            sorting = EntitySorting.LastName_Asc;

        OnSortClass?.Invoke(sorting, classID);
    }

    /// <summary>
    /// Shows sorted students for a class or an error message.
    /// </summary>
    public void SetSortedClass(StudentViewData studentData)
    {
        if (studentData.StatusCode != StatusCode.Success)
        {
            Console.Clear();
            Console.WriteLine("Could not fetch students for that class.");
            Console.WriteLine("Press any button to go back to class selection.");
            Console.ReadKey();
            step = 0;
            if (cachedClassData != null)
                PrintAllClasses(cachedClassData.ClassList);
            else
                OnCancel?.Invoke();
            return;
        }

        StringBuilder sb = new();
        foreach (var s in studentData.StudentList)
        {
            sb.AppendLine($"First name : {s.FirstName} Last Name {s.LastName}");
        }

        string classList = sb.ToString();

        Console.Clear();
        Console.WriteLine(classList);
        OnWriteCancel?.Invoke();
        WriteBack();
        ListenForInput();
    }

    /// <summary>
    /// Receives the class list and displays it, or an error message.
    /// </summary>
    public void SetClasses(ClassViewData classes)
    {
        if (classes.StatusCode != StatusCode.Success)
        {
            Console.Clear();
            Console.WriteLine("Could not fetch classes from the database.");
            Console.WriteLine("Press any button to go back.");
            Console.ReadKey();
            OnCancel?.Invoke();
            return;
        }

        cachedClassData = classes;
        PrintAllClasses(classes.ClassList);
    }

    /// <summary>
    /// Writes the instruction for going back to class selection.
    /// </summary>
    private void WriteBack() => Console.WriteLine("Press B to go back to class selection.");



}
