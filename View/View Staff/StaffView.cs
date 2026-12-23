using System;
using Labb_3_Anropa_Databas.DTO.Staff_Data;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.View.View_Staff;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Labb_3_Anropa_Databas.View;

public class StaffView : AppView
{

    private readonly string pageHeader = "This is the staff page maddafakka";

    private StaffStartPage? staffStartPage;
    private StaffGeneralViewPage? generalViewPage;
    private StaffOccupationViewPage? occupationViewPage;
    private StaffDepartmentViewPage? departmentViewPage;
    private StaffCreationPage? createStaffPage;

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
                //departmentViewPage.Start();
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
    

    public override void Dispose()
    {
        throw new NotImplementedException();
    }
}
