using System;
using System.ClientModel.Primitives;
using Labb_3_Anropa_Databas.Controllers;

namespace Labb_3_Anropa_Databas.View.Student;

public class StudentStartPage
{

    public Action<string>? UserMenuChoice;
    public Action? OnWriteQuit;
    private readonly string entryPageInstructions = string.Join(Environment.NewLine,
    "Menu Options",
    "1. Show Students",
    "2. Add Student");

    public void DrawPage()
    {
        string answer;
        while (true)
        {
            Console.WriteLine(entryPageInstructions);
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
        return input == "1"|| input == "2";
    }
}
