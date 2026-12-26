using System.Text;
using Labb_3_Anropa_Databas.DTO;
using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.View;

public class StudentViewPage
{
    private enum StudentViewState
    {
        Sorting,
        Overview,
        DetailedView
    }

    #region Events
    public Action? OnWriteCancel;
    public Action? OnCancel;
    public Action<EntitySorting>? OnFetchStudents;
    #endregion
    
    private StudentViewState currentViewState;
    private int step = 0;
    private readonly string[] filterPrompts = [
        string.Join(Environment.NewLine,
        "Menu Options",
        "1. Order by first name",
        "2. Order by last name"),
        string.Join(Environment.NewLine,
        "Menu Options",
        "1. Order by ascending",
        "2. Order by descending"),
        string.Join(Environment.NewLine,
        "Menu Options",
        "Type in student ID for more information.")
    ];

    private bool sortOnFirstName;
    private bool orderByDesc;
    private IReadOnlyList<StudentClassData>? cachedStudents;

    /// <summary>
    /// Starts the student page and begins with sorting choices.
    /// </summary>
    public void Start()
    {
        step = 0;
        currentViewState = StudentViewState.Sorting;
        PrintOptions();
    }

    /// <summary>
    /// Shows the current prompt and reads the user's input.
    /// </summary>
    private void PrintOptions()
    {
        Console.WriteLine(filterPrompts[step]);
        OnWriteCancel?.Invoke();
        ListenForInput();
    }

    /// <summary>
    /// Reads input and passes it to the correct step or cancels.
    /// </summary>
    private void ListenForInput()
    {
        string input = UserInput();

        if (input == "c")
        {
            StudentCancel();
            return;
        }

        if (currentViewState == StudentViewState.DetailedView) //at detailed view we only allow cancel
        {
            ListenForInput();
            return;
        }

        if (step < 2)
            FilterStudent(input);
        else
            SelectStudent(input);
    }

    /// <summary>
    /// Handles cancel depending on whether the user is in sorting, overview or detail view.
    /// </summary>
    private void StudentCancel()
    {
        switch (currentViewState)
        {
            case StudentViewState.Sorting:
                OnCancel?.Invoke();
                break;
            case StudentViewState.Overview:
                OnCancel?.Invoke();
                break;
            case StudentViewState.DetailedView:
                step = 2;
                PrintStudentOverview();
                PrintOptions();
                break;
        }
    }

    /// <summary>
    /// Reads and normalizes the user's input.
    /// </summary>
    private static string UserInput()
    {
        string userInput = Console.ReadLine() ?? "";

        string userInputTL = userInput.Trim().ToLower();
        return userInputTL;
    }

    /// <summary>
    /// Handles the choice of sort field and sort direction.
    /// </summary>
    private void FilterStudent(string input)
    {
        bool validated = ValidateInput(input);

        if (!validated)
        {
            Console.Clear();
            Console.WriteLine("Please type in a valid choice.");
            PrintOptions();
            return;
        }

        switch (step)
        {
            case 0:
                sortOnFirstName = input == "1";
                break;
            case 1:
                orderByDesc = input == "2";
                break;
        }

        step++;

        if (step < 2)
        {
            Console.Clear();
            PrintOptions();
        }
        else
            RequestStudents();

    }

    /// <summary>
    /// Receives the student list, shows the overview and continues to the ID prompt.
    /// </summary>
    public void DisplayStudents(StudentClassViewData students)
    {
        if (students.StatusCode != StatusCode.Success)
        {
            Console.Clear();
            Console.WriteLine("Could not fetch students from the database.");
            Console.WriteLine("Press any button to go back.");
            Console.ReadKey();
            OnCancel?.Invoke();
            return;
        }

        cachedStudents = students.Students;
        PrintStudentOverview();
        PrintOptions();
    }

    /// <summary>
    /// Prints the overview with all students.
    /// </summary>
    private void PrintStudentOverview()
    {
        currentViewState = StudentViewState.Overview;
        Console.Clear();
        StringBuilder sb = new();
        foreach (var student in cachedStudents!)
        {
            sb.AppendLine($"ID {student.StudentID}, First name {student.FirstName}, Last name {student.LastName}");
        }

        Console.WriteLine(sb.ToString());
    }
    /// <summary>
    /// Prints detailed information about a student.
    /// </summary>
    private void PrintStudentDetailed(StudentClassData student)
    {
        currentViewState = StudentViewState.DetailedView;
        StringBuilder sb = new();
        Console.Clear();
        Console.WriteLine("Student Detailed View");
        sb.AppendLine($"Student First Name : {student.FirstName}");
        sb.AppendLine($"Student Last Name : {student.LastName}");
        sb.AppendLine($"Student Class : {student.ClassName}");
        if (student.RegisteredCourses != null)
        {
            sb.AppendLine("Registered Courses : ");
            foreach (var c in student.RegisteredCourses)
                sb.AppendLine($"Course Name {c.Name} {(c.Grade != null ? $"Course Grade : {c.Grade}" : "No Grade Yet")}");
        }
        else
        {
            sb.AppendLine("Student has no registered courses. Slacker.");
        }

        string details = sb.ToString();
        Console.WriteLine(details);
        OnWriteCancel?.Invoke();
        ListenForInput();
    }

    /// <summary>
    /// Checks that the student ID exists in the cached list and shows the detail view.
    /// </summary>
    private void SelectStudent(string input)
    {
        bool selectedStudent;
        if (int.TryParse(input, out int val))
        {
            if (cachedStudents!.Any(s => s.StudentID == val))
                selectedStudent = true;
            else
                selectedStudent = false;
        }
        else
            selectedStudent = false;


        if (selectedStudent)
        {
            Console.Clear();
            DisplayStudentDetail(val);
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Please enter a valid student ID");
            PrintStudentOverview();
            PrintOptions();
        }
    }

    /// <summary>
    /// Looks up and displays details for a selected student.
    /// </summary>
    private void DisplayStudentDetail(int studentID)
    {
        StudentClassData studentData = cachedStudents!.First(s => s.StudentID == studentID);
        PrintStudentDetailed(studentData);
    }

    /// <summary>
    /// Checks that the choice is 1 or 2.
    /// </summary>
    private bool ValidateInput(string input) => input == "1" || input == "2";

    /// <summary>
    /// Translates the sorting choices and requests students from the service.
    /// </summary>
    private void RequestStudents()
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

        OnFetchStudents?.Invoke(sorting);
    }

}
