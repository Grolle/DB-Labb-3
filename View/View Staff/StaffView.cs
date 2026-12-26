using Labb_3_Anropa_Databas.DTO;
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
    public Action? OnRequestDepartments;
    public Action<int>? OnRequestStaffByDepartment;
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

    /// <summary>
    /// Creates the staff view's subpages and wires their events.
    /// </summary>
    public override void Awake()
    {
        staffStartPage = new();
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
        departmentViewPage.OnCancel += Start;
        departmentViewPage.OnWriteCancel += WriteCancel;
        departmentViewPage.OnFetchDepartments += FetchDepartments;
        departmentViewPage.OnFetchStaffByDepartment += FetchStaffByDepartment;

        createStaffPage = new();
        createStaffPage.OnCancel += Start;
        createStaffPage.OnWriteCancel += WriteCancel;
        createStaffPage.OnSaveStaff += SaveStaff;
        createStaffPage.OnValidatePositionID += ValidatePositionID;
    }

    /// <summary>
    /// Clears the screen, draws the header and starts the staff menu.
    /// </summary>
    public override void Start()
    {
        Console.Clear();
        Draw(pageHeader);
        staffStartPage!.Start();
    }
    /// <summary>
    /// Handles the user's choice in the staff menu.
    /// </summary>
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
                OnNewView?.Invoke(Enums.ApplicationView.Start);
                break;
        }
    }

    #region View Calls
    /// <summary>
    /// Forwards a request for sorted staff to the service.
    /// </summary>
    private void FetchSortedStaff(EntitySorting sorting)
    {
        OnRequestSortedStaff?.Invoke(sorting);
    }

    /// <summary>
    /// Forwards a request for all positions to the service.
    /// </summary>
    private void FetchAllStaffPositions()
    {
        OnRequestAllStaffPositions?.Invoke();
    }

    /// <summary>
    /// Forwards a request for staff for a position.
    /// </summary>
    private void FetchStaffByPositionID(int id)
    {
        OnRequestFetchStaffByPositionID?.Invoke(id);
    }

    /// <summary>
    /// Forwards a request for all departments.
    /// </summary>
    private void FetchDepartments()
    {
        OnRequestDepartments?.Invoke();
    }

    /// <summary>
    /// Forwards a request for staff in a department.
    /// </summary>
    private void FetchStaffByDepartment(int departmentID)
    {
        OnRequestStaffByDepartment?.Invoke(departmentID);
    }

    /// <summary>
    /// Forwards staff data that should be saved.
    /// </summary>
    private void SaveStaff(StaffSaveData saveData)
    {
        OnRequestSaveStaff?.Invoke(saveData);
    }

    /// <summary>
    /// Forwards a check of a position ID.
    /// </summary>
    private void ValidatePositionID(int id)
    {
        OnRequestValidatePositionID?.Invoke(id);
    }
    #endregion

    #region Backend Calls
    /// <summary>
    /// Sends the result of the staff save to the creation page.
    /// </summary>
    public void StaffSaved(StatusCode status)
    {
        bool success = status == StatusCode.Success;
        createStaffPage!.StaffAdded(success);
    }
    /// <summary>
    /// Sends positions to the page for filtering by position.
    /// </summary>
    public void SetAllPositions(PositionViewData positionViewData)
    {
        occupationViewPage!.SetAllPositions(positionViewData);
    }
    /// <summary>
    /// Sends sorted staff to the general staff view.
    /// </summary>
    public void SetAllStaffSorted(StaffViewData staffViewData)
    {
        generalViewPage!.DisplayStaff(staffViewData);
    }
    /// <summary>
    /// Sends staff for a position to the page for filtering by position.
    /// </summary>
    public void SetStaffOnPosition(StaffViewData staffViewData)
    {
        occupationViewPage!.SetStaffOnPosition(staffViewData);
    }
    /// <summary>
    /// Sends the department list to the department page.
    /// </summary>
    public void SetAllDepartments(DepartmentViewData departmentViewData)
    {
        departmentViewPage!.SetDepartmentData(departmentViewData);
    }
    /// <summary>
    /// Sends staff for a department to the department page.
    /// </summary>
    public void SetStaffByDepartment(StaffViewData staffViewData)
    {
        departmentViewPage!.SetStaffByDepartment(staffViewData);
    }
    /// <summary>
    /// Sends the result of the position check to the creation page.
    /// </summary>
    public void PositionIdIsValid(StatusCode statusCode) => createStaffPage!.PositionIdValid(statusCode == StatusCode.Success);
    #endregion


    /// <summary>
    /// Clears the view's events.
    /// </summary>
    public override void Dispose()
    {
        staffStartPage!.OnUserMenuChoice -= StartMenuChoice;

        generalViewPage!.OnWriteCancel -= WriteCancel;
        generalViewPage!.OnCancel -= Start;
        generalViewPage!.OnFetchStaff -= FetchSortedStaff;

        occupationViewPage!.OnCancel -= Start;
        occupationViewPage!.OnWriteCancel -= WriteCancel;
        occupationViewPage!.OnFetchAllPositions -= FetchAllStaffPositions;
        occupationViewPage!.OnFetchStaffOnPositionID -= FetchStaffByPositionID;

        departmentViewPage!.OnCancel -= Start;
        departmentViewPage!.OnWriteCancel -= WriteCancel;
        departmentViewPage!.OnFetchDepartments -= FetchDepartments;
        departmentViewPage!.OnFetchStaffByDepartment -= FetchStaffByDepartment;


        createStaffPage!.OnCancel -= Start;
        createStaffPage!.OnWriteCancel -= WriteCancel;
        createStaffPage!.OnSaveStaff -= SaveStaff;
        createStaffPage!.OnValidatePositionID -= ValidatePositionID;


        OnRequestSortedStaff = null;
        OnRequestAllStaffPositions = null;
        OnRequestFetchStaffByPositionID = null;
        OnRequestDepartments = null;
        OnRequestStaffByDepartment = null;
        OnRequestSaveStaff = null;
        OnRequestValidatePositionID = null;
    }
}
