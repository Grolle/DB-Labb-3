using Labb_3_Anropa_Databas.Controllers;
using Labb_3_Anropa_Databas.Data;
using Labb_3_Anropa_Databas.DTO;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.View;

namespace Labb_3_Anropa_Databas.Services;

public abstract class ViewService(InputHandler inputHandler) : IDisposable
{
    public Action<ApplicationViewData>? OnViewDataUpdate { get; set; }
    public Action<ApplicationDbRequest>? OnStateDataUpdate { get; set; }
    public Action<ApplicationView>? OnNewView { get; set; }
    public Action? OnExit{ get; set; }
    protected InputHandler inputHandler = inputHandler;

    private readonly string cancel = "Press 'C' to go back to Class Page Options";
    private readonly string quit = "Press 'Q' to return to main page";

    public virtual void Start()
    {
        InputStartListener();
        Init();
    }

    //used to subscribe to view events
    public abstract void AttachAppView(AppView appView);

    public abstract void Init();

    protected virtual void InputStartListener()
    {
        inputHandler.OnInput += OnViewInput;
    }

    protected virtual void InputStopListen()
    {
        inputHandler.OnInput -= OnViewInput;
    }

    protected abstract void OnViewInput(string input);

    protected virtual void WriteText(string text, bool clear)
    {
        OnViewDataUpdate?.Invoke(new ApplicationViewData
        {
            ViewText = text,
            ClearOnDraw = clear,
        });
    }

    protected void WriteCancel() => WriteText(cancel, false);
    protected void WriteQuit() => WriteText(quit, false);

    public virtual void Dispose()
    {
        OnViewDataUpdate = null;
        OnStateDataUpdate = null;
        OnNewView = null;
        inputHandler.Dispose();
        InputStopListen();
    }


    public static ViewService GenerateViewService(ApplicationView appView)
    {
        InputHandler inputHandler = new();
        return appView switch
        {
            ApplicationView.Start => new StartViewService(inputHandler),
            ApplicationView.Classes => new ClassViewService(inputHandler),
            ApplicationView.Courses => new CoursesViewService(inputHandler),
            ApplicationView.Staff => new StaffViewService(inputHandler),
            ApplicationView.Students => new StudentViewService(inputHandler),
            _ => throw new ArgumentException($"Cannot build service for {appView}")
        };
    }
}
