using Labb_3_Anropa_Databas.DTO.Positions;
using Labb_3_Anropa_Databas.DTO.Staff_Data;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.Models;
using Labb_3_Anropa_Databas.View.View_Staff;

namespace Labb_3_Anropa_Databas.View;

public class StaffView : AppView
{

    private readonly string pageHeader = "This is the staff page maddafakka";

    #region Actions
    public Action<EntitySorting>? OnRequestSortedStaff;
    public Action? OnRequestAllStaffPositions;
    public Action<int>? OnRequestFetchStaffByPositionID;
    public Action<StaffSaveData>? OnRequestSaveStaff;
    public Action<int>? OnRequestValidatePositionID;
    #endregion

    #region Pages
    private StaffStartPage? staffStartPage;
    private StaffGeneralViewPage? generalViewPage;
    private StaffOccupationViewPage? occupationViewPage;
    private StaffDepartmentViewPage? departmentViewPage;
    private StaffCreationPage? createStaffPage;
    #endregion
    public override void Awake()
    {
        staffStartPage = new();
        staffStartPage.OnWriteQuit += WriteCancel;
        staffStartPage.OnUserMenuChoice += StartMenuChoice;

        generalViewPage = new();
        generalViewPage.OnWriteCancel += WriteCancel;
        generalViewPage.OnCancel += Start;
        generalViewPage.OnFetchStaff += FetchSortedStaff;

        occupationViewPage = new();
        occupationViewPage.OnCancel += Start;
        occupationViewPage.OnWriteCancel += WriteCancel;
        occupationViewPage.OnFetchAllPositions += FetchAllStaffPositions;
        occupationViewPage.OnFetchStaffOnPositionID += FetchStaffByPositionID;

        departmentViewPage = new();

        createStaffPage = new();
        createStaffPage.OnCancel += Start;
        createStaffPage.OnWriteCancel += WriteCancel;
        createStaffPage.OnSaveStaff += SaveStaff;
        createStaffPage.OnValidatePositionID += ValidatePositionID;
    }

    public override void Start()
    {
        Console.Clear();
        Draw(pageHeader);
        staffStartPage!.Start();
    }
    private void StartMenuChoice(string choice)
    {
        switch (choice)
        {
            case "1":
                generalViewPage!.Start();
                break;
            case "2":
                departmentViewPage!.Start();
                break;
            case "3":
                occupationViewPage!.Start();
                break;
            case "4":
                createStaffPage!.Start();
                break;
            case "5":
                OnQuitView?.Invoke();
                break;
        }
    }

    #region View Calls
    private void FetchSortedStaff(EntitySorting sorting)
    {

    }

    private void FetchAllStaffPositions()
    {

    }

    private void FetchStaffByPositionID(int id)
    {

    }

    private void SaveStaff(StaffSaveData saveData)
    {

    }

    private void ValidatePositionID(int id)
    {

    }
    #endregion

    #region Backend Calls
    public void StaffSaved(StatusCode status)
    {
        bool success = status == StatusCode.Success;
        createStaffPage!.StaffAdded(success);
    }
    public void SetAllPositions(PositionViewData positionViewData)
    {
        occupationViewPage!.SetAllPositions(positionViewData);
    }
    public void SetAllStaffSorted(StaffViewData staffViewData)
    {
        generalViewPage!.DisplayStaff(staffViewData);
    }
    public void SetStaffOnPosition(StaffViewData staffViewData)
    {
        occupationViewPage!.SetStaffOnPosition(staffViewData);
    }
    public void PositionIdIsValid(StatusCode statusCode) => createStaffPage!.PositionIdValid(statusCode == StatusCode.Success);
    #endregion


    public override void Dispose()
    {
        throw new NotImplementedException();
    }
}
