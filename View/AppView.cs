using System;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.Models;

namespace Labb_3_Anropa_Databas.View;

public abstract class AppView
{

    public AppView()
    {
        Start();
    }

    public abstract void Start();
    public abstract void Draw(string page);

    public abstract void Clear();

    public static AppView GenerateAppView(ApplicationView view)
    {
        return view switch
        {
            ApplicationView.Start => new StartView(),
            ApplicationView.Students => new StudentView(),
            ApplicationView.Classes => new ClassView(),
            ApplicationView.Staff => new StaffView(),
            _ => throw new NotSupportedException($"{view} is not an AppView")
        };
    }
}
