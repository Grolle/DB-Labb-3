using System;

namespace Labb_3_Anropa_Databas.View.View_Staff;

public class StaffStartPage
{

    public Action<string>? OnUserMenuChoice;
    public Action? OnWriteQuit;

    private string pageInstructions = string.Join(Environment.NewLine,
        "1. Show all staff.",
        "2. Show staff by department.",
        "3. Filter staff by occupation.",
        "4. Create new staff profile.",
        "5. Quit to main menu."
    );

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

        OnUserMenuChoice?.Invoke(answer);
    }

    private static bool Validate(string input)
    {
        return input == "1" || input == "2" || input == "3" || input == "4" || input == "5";
    }
}
