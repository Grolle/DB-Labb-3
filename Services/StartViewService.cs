using Labb_3_Anropa_Databas.Controllers;
using Labb_3_Anropa_Databas.DTO;
using Labb_3_Anropa_Databas.Enums;
namespace Labb_3_Anropa_Databas.Services;

public class StartViewService(InputHandler inputHandler) : ViewService(inputHandler)
{
    public override void Init()
    {
        inputHandler.ListenForInput();
    }

    protected override void OnViewInput(string input)
    {
        if (int.TryParse(input, out int choice))
        {
            switch (choice)
            {
                case 1:
                    OnNewView?.Invoke(ApplicationView.Students);
                    break;
                case 2:
                    OnNewView?.Invoke(ApplicationView.Staff);
                    break;
                case 3:
                    OnNewView?.Invoke(ApplicationView.Classes);
                    break;
                case 4:
                    OnNewView?.Invoke(ApplicationView.Courses);
                    break;
                case 5:
                    OnExit?.Invoke();
                    break;
                default:
                    WrongInput();
                    inputHandler.ListenForInput();
                    break;
            }
        }
        else
        {
            WrongInput();
            inputHandler.ListenForInput();
        }

    }

    private void WrongInput() => OnViewDataUpdate?.Invoke(new ApplicationViewData
    {
        ViewText = "Please, for the love of god type in correct value.",
        ClearOnDraw = true,
    });
}
