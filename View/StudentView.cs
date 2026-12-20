using System;

namespace Labb_3_Anropa_Databas.View;

public class StudentView : AppView
{

    private readonly string pageHeader = "This is the student page maddafakka";

    public override void Start()
    {
        Draw(pageHeader);
    }

    public override void Draw(string page)
    {
        Console.WriteLine(page);
    }
    
    public override void Clear()
    {
        Console.Clear();
        Draw(pageHeader);
    }

}
