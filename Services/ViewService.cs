using Labb_3_Anropa_Databas.Controllers;
using Labb_3_Anropa_Databas.Data;
using Labb_3_Anropa_Databas.DTO;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.View;

namespace Labb_3_Anropa_Databas.Services;

public abstract class ViewService() : IDisposable
{
    public Action<ApplicationView>? OnViewDataUpdate { get; set; }
    public Action<ApplicationDbRequest>? OnStateDataUpdate { get; set; }

    /// <summary>
    /// Clears the service's events when the service is no longer used.
    /// </summary>
    public virtual void Dispose()
    {
        OnViewDataUpdate = null;
        OnStateDataUpdate = null;
    }

    /// <summary>
    /// Wires the service to the view that will be shown.
    /// </summary>
    public abstract void ServeView(AppView view);

    /// <summary>
    /// Forwards a request to switch view to the controller.
    /// </summary>
    protected virtual void OnNewView(ApplicationView view) => OnViewDataUpdate?.Invoke(view);


    /// <summary>
    /// Creates the correct service for the specified view.
    /// </summary>
    public static ViewService GenerateViewService(ApplicationView appView)
    {
        return appView switch
        {
            ApplicationView.Start => new StartViewService(),
            ApplicationView.Classes => new ClassViewService(),
            ApplicationView.Courses => new CoursesViewService(),
            ApplicationView.Staff => new StaffViewService(),
            ApplicationView.Students => new StudentViewService(),
            _ => throw new ArgumentException($"Cannot build service for {appView}")
        };
    }
}
