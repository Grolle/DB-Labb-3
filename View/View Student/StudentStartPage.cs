using System;
using System.ClientModel.Primitives;
using Labb_3_Anropa_Databas.Controllers;

namespace Labb_3_Anropa_Databas.View.Student;

public class StudentStartPage
{
    public Action<string>? UserMenuChoice;
    private readonly string pageInstructions = string.Join(Environment.NewLine,
        "Menu Options",
        "1. Show Students",
        "2. Add Student",
        "3. Go to start menu.");

    /// <summary>
    /// Shows the student menu and reads the user's menu choice.
    /// </summary>
    public void Start()
    {
        string answer;
        while (true)
        {
            Console.WriteLine(pageInstructions);

            answer = (Console.ReadLine() ?? "").Trim();

            Console.Clear();
            
            var validAnswer = Validate(answer);

            if (validAnswer)
                break;
        }

        UserMenuChoice?.Invoke(answer);
    }

    /// <summary>
    /// Checks that the menu choice is one of the allowed options.
    /// </summary>
    private static bool Validate(string input)
    {
        return input == "1"|| input == "2" || input == "3";
    }
}
