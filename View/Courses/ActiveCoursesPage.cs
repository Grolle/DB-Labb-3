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
    public void Start()
    {
        Console.Clear();
        Console.WriteLine(startPrompt);
        Console.ReadKey();

        RequestActiveCourses();
    }

    private void RequestActiveCourses()
    {
        Console.Clear();
        OnRequestActiveCourses?.Invoke();
    }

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

    private void PrintOptions()
    {
        OnWriteCancel?.Invoke();
        ListenForInput();
    }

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

