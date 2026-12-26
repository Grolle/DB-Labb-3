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

    /// <summary>
    /// The start view has no subpages to initialize.
    /// </summary>
    public override void Awake()
    {
    }

    /// <summary>
    /// Clears the screen, shows the main menu and reads the user's choice.
    /// </summary>
    public override void Start()
    {
        Console.Clear();
        Draw(pageHeader);
        Draw(instructions);
        ReadInput();
    }

    /// <summary>
    /// Writes a line to the console.
    /// </summary>
    public override void Draw(string page)
    {
        Console.WriteLine(page);
    }

    /// <summary>
    /// Reads the user's menu choice and requests a switch to the correct view.
    /// </summary>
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


    /// <summary>
    /// Clears the view's events.
    /// </summary>
    public override void Dispose()
    {
        OnApplicationExit = null;
        OnNewView = null;
    }
}
