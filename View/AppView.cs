using System;
using System.IO.Compression;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.Models;

namespace Labb_3_Anropa_Databas.View;

public abstract class AppView : IDisposable
{

    public Action<ApplicationView>? OnNewView;

    public abstract void Awake();
    public abstract void Start();
    public virtual void Draw(string content)
    {
        Console.WriteLine(content);
    }

    protected virtual void WriteToDB() => Console.WriteLine("Writing to database..");
    protected virtual void ReadFromDB() => Console.WriteLine("Reading from databse..");
    public virtual void WriteQuit() => Draw("Press Q to quit to main menu.");
    public virtual void WriteCancel() => Draw("Press C to cancel operation.");

    public static AppView GenerateAppView(ApplicationView view)
    {
        return view switch
        {
            ApplicationView.Start => new StartView(),
            ApplicationView.Students => new StudentView(),
            ApplicationView.Classes => new ClassView(),
            ApplicationView.Courses => new CourseView(),
            ApplicationView.Staff => new StaffView(),
            _ => throw new NotSupportedException($"{view} is not an AppView")
        };
    }

    public abstract void Dispose();
}
