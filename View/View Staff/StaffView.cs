using System;
using Labb_3_Anropa_Databas.View.View_Staff;

namespace Labb_3_Anropa_Databas.View;

public class StaffView : AppView
{

    private readonly string pageHeader = "This is the staff page maddafakka";

    private StaffGeneralViewPage? generalViewPage;
    private StaffOccupationViewPage? occupationViewPage;
    private StaffDepartmentViewPage? departmentViewPage;

    public override void Awake()
    {
        generalViewPage = new();
        occupationViewPage = new();
        departmentViewPage = new();
    }

    public override void Start()
    {
        Draw(pageHeader);
    }


    public override void Dispose()
    {
        throw new NotImplementedException();
    }
}
