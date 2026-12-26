using System;
using System.Text;
using Labb_3_Anropa_Databas.DTO.Courses;
using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.View.Courses;
public class ActiveCoursesPage
{
    #region Events
    public Action? OnRequestActiveCourses;
    public Action? OnWriteCancel;
    public Action? OnCancel;
    #endregion

    private readonly string startPrompt = "Press any button to show all active courses.";

    /// <summary>
    /// Shows a start prompt, waits for a key press and fetches active courses.
    /// </summary>
    public void Start()
    {
        Console.Clear();
        Console.WriteLine(startPrompt);
        Console.ReadKey();

        RequestActiveCourses();
    }

    /// <summary>
    /// Requests active courses from the service.
    /// </summary>
    private void RequestActiveCourses()
    {
        Console.Clear();
        OnRequestActiveCourses?.Invoke();
    }

    /// <summary>
    /// Displays active courses or an error message and lets the user continue.
    /// </summary>
    public void SetActiveCourses(ActiveCourseViewData courses)
    {
        Console.Clear();

        if (courses.StatusCode != StatusCode.Success)
        {
            Console.WriteLine("Could not connect to DB to get active courses meep meep");
        }
        else
        {
            StringBuilder sb = new();
            foreach (var c in courses.Courses)
            {
                sb.AppendLine($"ID : {c.ID}, Name : {c.Name}");
            }

            Console.WriteLine(sb.ToString());
        }

        PrintOptions();
    }

    /// <summary>
    /// Shows the cancel instruction and reads the user's input.
    /// </summary>
    private void PrintOptions()
    {
        OnWriteCancel?.Invoke();
        ListenForInput();
    }

    /// <summary>
    /// Reads input. C cancels; otherwise the page restarts.
    /// </summary>
    private void ListenForInput()
    {
        string userInput = Console.ReadLine() ?? "";
        string inputTL = userInput.Trim().ToLower();

        if (inputTL == "c")
            OnCancel?.Invoke();
        else
            Start();
    }
}
