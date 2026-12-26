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

    public void Start()
    {
        step = 0;
        currentViewState = StudentViewState.Sorting;
        PrintOptions();
    }

    private void PrintOptions()
    {
        Console.WriteLine(filterPrompts[step]);
        OnWriteCancel?.Invoke();
        ListenForInput();
    }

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

    private static string UserInput()
    {
        string userInput = Console.ReadLine() ?? "";

        string userInputTL = userInput.Trim().ToLower();
        return userInputTL;
    }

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

    private void DisplayStudentDetail(int studentID)
    {
        StudentClassData studentData = cachedStudents!.First(s => s.StudentID == studentID);
        PrintStudentDetailed(studentData);
    }

    private bool ValidateInput(string input) => input == "1" || input == "2";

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
