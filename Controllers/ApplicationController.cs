using Labb_3_Anropa_Databas.Data;
using Labb_3_Anropa_Databas.DTO;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.Services;
using Labb_3_Anropa_Databas.View;

namespace Labb_3_Anropa_Databas.Controllers;

public class ApplicationController
{
    private AppView? currentView;
    private ViewService? currentViewService;

    /// <summary>
    /// Starts the application and loads the start view.
    /// </summary>
    public void Run()
    {
        ApplicationNewView(ApplicationView.Start);
    }

    /// <summary>
    /// Requests that a new view be loaded.
    /// </summary>
    private void ApplicationNewView(ApplicationView newView)
    {
        LoadNewView(newView);
    }

    /// <summary>
    /// Runs a database request in a new DbContext and sends the result to the request's callback.
    /// </summary>
    private void ApplicationDbCall(ApplicationDbRequest dbRequest)
    {
        using var dbContext = new SchoolDBContext();
        var result = dbRequest.Exectute(dbContext);
        dbRequest.OnDbResult.Invoke(result);
    }

    /// <summary>
    /// Exits the entire application.
    /// </summary>
    private void ExitApplication()
    {
        Environment.Exit(0);
    }

    /// <summary>
    /// Disposes the current view and service, creates the next view and service, wires them together and starts the view.
    /// </summary>
    private void LoadNewView(ApplicationView appView)
    {
        currentViewService?.Dispose();
        currentView?.Dispose();

        currentView = AppView.GenerateAppView(appView);
        currentView.Awake();

        currentViewService = ViewService.GenerateViewService(appView);

        currentViewService.OnStateDataUpdate += ApplicationDbCall;
        currentViewService.OnViewDataUpdate += ApplicationNewView;

        currentViewService.ServeView(currentView);

        if (currentViewService is StartViewService startService)
            startService.OnExit += ExitApplication;

        currentView.Start();
    }
        
    
}
