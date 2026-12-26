using System;
using System.IO.Compression;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.Models;

namespace Labb_3_Anropa_Databas.View;

public abstract class AppView : IDisposable
{

    public Action<ApplicationView>? OnNewView;

    /// <summary>
    /// Initializes the view's subpages and wires their events.
    /// </summary>
    public abstract void Awake();

    /// <summary>
    /// Starts the view and shows its menu.
    /// </summary>
    public abstract void Start();

    /// <summary>
    /// Writes text to the console.
    /// </summary>
    public virtual void Draw(string content)
    {
        Console.WriteLine(content);
    }

    /// <summary>
    /// Writes a simple information line when data is about to be saved.
    /// </summary>
    protected virtual void WriteToDB() => Console.WriteLine("Writing to database..");

    /// <summary>
    /// Writes a simple information line when data is about to be read.
    /// </summary>
    protected virtual void ReadFromDB() => Console.WriteLine("Reading from databse..");

    /// <summary>
    /// Shows information about how the user exits the view.
    /// </summary>
    public virtual void WriteQuit() => Draw("Press Q to quit to main menu.");

    /// <summary>
    /// Shows information about how the user cancels an operation.
    /// </summary>
    public virtual void WriteCancel() => Draw("Press C to cancel operation.");

    /// <summary>
    /// Creates the correct view for the specified view choice.
    /// </summary>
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

    /// <summary>
    /// Clears the view's events and resources.
    /// </summary>
    public abstract void Dispose();
}
