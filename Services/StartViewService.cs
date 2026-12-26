using Labb_3_Anropa_Databas.Controllers;
using Labb_3_Anropa_Databas.DTO;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.View;
namespace Labb_3_Anropa_Databas.Services;

public class StartViewService : ViewService
{
    public Action? OnExit;
    private StartView? startView;
    public override void ServeView(AppView view)
    {
        if (view is not StartView) throw new FormatException("Wrong view thre buddeh!");

        startView = view as StartView;
        startView!.OnNewView += OnNewView;
        startView!.OnApplicationExit += Exit;
    }

    private void Exit()
    {
        OnExit?.Invoke();
    }

    public override void Dispose()
    {
        base.Dispose();
        OnExit = null;
    }

}
