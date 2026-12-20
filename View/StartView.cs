namespace Labb_3_Anropa_Databas.View;

public class StartView : AppView
{
    private readonly string pageHeader = "This is the startview maddafakka";
    private readonly string instructions = string.Join(Environment.NewLine,
        "Menu Options",
        "1. Show Student Page",
        "2. Show Staff Page",
        "3. Show Class Page",
        "4. Show Courses Page <not yet implemented!>",
        "5. Exit Application");

    public override void Start()
    {
        Console.Clear();
        Draw(pageHeader);
        Draw(instructions);
    }

    public override void Draw(string page)
    {
        Console.WriteLine(page);
    }

    public override void Clear()
    {
        Console.Clear();
        Draw(pageHeader);
        Draw(instructions);
    }

}
