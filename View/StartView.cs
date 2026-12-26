using Microsoft.Identity.Client;

namespace Labb_3_Anropa_Databas.View;

public class StartView : AppView
{
    public Action? OnApplicationExit;
    private readonly string pageHeader = "This is the startview maddafakka";
    private readonly string instructions = string.Join(Environment.NewLine,
        "Menu Options",
        "1. Show Student Page",
        "2. Show Staff Page",
        "3. Show Class Page",
        "4. Show Courses Page.",
        "5. Exit Application");

    public override void Awake()
    {
    }

    public override void Start()
    {
        Console.Clear();
        Draw(pageHeader);
        Draw(instructions);
        ReadInput();
    }

    public override void Draw(string page)
    {
        Console.WriteLine(page);
    }

    private void ReadInput()
    {
        string userInput = (Console.ReadLine() ?? "").Trim().ToLower();

        switch (userInput)
        {
            case "1":
                OnNewView?.Invoke(Enums.ApplicationView.Students);
                break;
            case "2":
                OnNewView?.Invoke(Enums.ApplicationView.Staff);
                break;
            case "3":
                OnNewView?.Invoke(Enums.ApplicationView.Classes);
                break;
            case "4":
                OnNewView?.Invoke(Enums.ApplicationView.Courses);
                break;
            case "5":
                OnApplicationExit?.Invoke();
                break;
            default:
                Console.Clear();
                Start();
                break;
        }
    }


    public override void Dispose()
    {
        OnApplicationExit = null;
        OnNewView = null;
    }
}
