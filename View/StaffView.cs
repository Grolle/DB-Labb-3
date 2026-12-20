using System;

namespace Labb_3_Anropa_Databas.View;

public class StaffView : AppView
{

    private readonly string pageHeader = "This is the staff page maddafakka";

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
