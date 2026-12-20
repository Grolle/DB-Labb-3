using Labb_3_Anropa_Databas.Data;
using Labb_3_Anropa_Databas.DTO;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.Services;
using Labb_3_Anropa_Databas.View;

namespace Labb_3_Anropa_Databas.Controllers;

public class ApplicationController(SchoolDBContext dbContext)
{
    private AppView currentView;
    private ViewService? currentViewService;

    public void Run()
    {
        LoadNewView(ApplicationView.Start);
    }

    private void ApplicationNewView(ApplicationView newView)
    {
        LoadNewView(newView);
    }
    
    private void ApplicationDbCall(ApplicationDbRequest dbRequest)
    {
        var result = dbRequest.Exectute(dbContext);
        dbRequest.OnDbResult.Invoke(result);
    }

    private void ApplicationViewCall(ApplicationViewData avd)
    {
        if (avd.ClearOnDraw)
            currentView.Clear();

        currentView.Draw(avd.ViewText);
    }

    private void LoadNewView(ApplicationView appView)
    {
        currentViewService?.Dispose();

        currentView = AppView.GenerateAppView(appView);

        currentViewService = ViewService.GenerateViewService(appView);

        currentViewService.OnNewView += ApplicationNewView;
        currentViewService.OnStateDataUpdate += ApplicationDbCall;
        currentViewService.OnViewDataUpdate += ApplicationViewCall;
        currentViewService.Start();
    }
        
    
}
