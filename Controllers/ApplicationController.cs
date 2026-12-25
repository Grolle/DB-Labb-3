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

    public void Run()
    {
        ApplicationNewView(ApplicationView.Start);
    }

    private void ApplicationNewView(ApplicationView newView)
    {
        LoadNewView(newView);
    }

    private void ApplicationDbCall(ApplicationDbRequest dbRequest)
    {
        using var dbContext = new SchoolDBContext();
        var result = dbRequest.Exectute(dbContext);
        dbRequest.OnDbResult.Invoke(result);
    }

    private void ExitApplication()
    {
        Environment.Exit(0);
    }

    private void LoadNewView(ApplicationView appView)
    {
        currentViewService?.Dispose();
        currentView?.Dispose();

        currentView = AppView.GenerateAppView(appView);

        currentViewService = ViewService.GenerateViewService(appView);

        currentViewService.OnStateDataUpdate += ApplicationDbCall;
        currentViewService.OnViewDataUpdate += ApplicationNewView;

        currentViewService.ServeView(currentView);

        if(appView == ApplicationView.Start)
        {
            var startService = (StartViewService)currentViewService;
            startService.OnExit += ExitApplication;
        }
    }
        
    
}
