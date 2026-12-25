using System;


namespace Labb_3_Anropa_Databas.View.Courses;

public class CourseStartPage
{
    public Action<string>? UserMenuChoice;
    public Action? OnWriteQuit;
    private readonly string pageInstructions = string.Join(Environment.NewLine,
        "Menu Options",
        "1. Show active courses",
        "2. Grade student",
        "3. Go to start menu.");

    public void Start()
    {
        string answer;
        while (true)
        {
            Console.WriteLine(pageInstructions);
            OnWriteQuit?.Invoke();

            answer = Console.ReadLine() ?? "";

            Console.Clear();

            var validAnswer = Validate(answer);

            if (validAnswer)
                break;
        }

        UserMenuChoice?.Invoke(answer);
    }

    private static bool Validate(string input)
    {
        return input == "1" || input == "2" || input == "3";
    }
}