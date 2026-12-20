using System.Text;
using Azure.Identity;
using Humanizer;
using Labb_3_Anropa_Databas.Controllers;
using Labb_3_Anropa_Databas.Data;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.Models;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace Labb_3_Anropa_Databas.Services;

public class StaffViewService(InputHandler inputHandler) : ViewService(inputHandler)
{
    private enum StaffViewState
    {
        Entry,
        SelectCategory,
        ShowAll,
        CreateEmployee,
        ConfirmAddEmployee
    }
    private StaffViewState internalState = StaffViewState.Entry;
    private Staff newStaff = new();
    private readonly IReadOnlyList<Position> currentPositions = [];

    private string entryPageInstructions = string.Join(Environment.NewLine,
        "1. Pick staff from positions.",
        "2. Show all staff.",
        "3. Create new employee."
    );

    private string[] instructionPrompts = [
        "Please type in ID of employee position you want to print.",
    ];

    private string[] creationPrompts =
    [
        "Please type in full name of employee.",
        "Please type in ID of employee position.",
    ];

    private readonly List<int> categoryIDs = [];
    private string? positions;
    private int createStep = 0;

    public override void Init()
    {
        internalState = StaffViewState.Entry;
        ShowEntry();
        WriteQuit();
        inputHandler.ListenForInput();
    }

    protected override void OnViewInput(string input)
    {
        string inputTL = input.Trim().ToLower();

        if (inputTL == "q")
        {
            OnNewView?.Invoke(ApplicationView.Start);
            return;
        }

        if (inputTL == "c")
        {
            if (internalState == StaffViewState.CreateEmployee)
                ResetAddStaff();

            internalState = StaffViewState.Entry;
            ShowEntry();
            WriteQuit();
            inputHandler.ListenForInput();
            return;
        }

        switch (internalState)
        {
            case StaffViewState.Entry:
                EntryInput(inputTL);
                break;
            case StaffViewState.SelectCategory:
                SelectCategory(inputTL);
                break;
            case StaffViewState.CreateEmployee:
                ShowCreateEmployee(input);
                break;
            case StaffViewState.ConfirmAddEmployee:
                break;
        }
        WriteQuit();
    }

    #region Display
    private void ShowAllStaff(string staff)
    {
        WriteText("Staff:", true);
        WriteText("\n\n\n", false);
        WriteText(staff, false);
        WriteCancel();
        inputHandler.ListenForInput();
    }
    #endregion

    #region Entry

    private void ShowEntry()
    {
        WriteText(entryPageInstructions, true);
    }

    private void EntryInput(string input)
    {
        if (input == "1")
        {
            FetchAllCategories(OnAllCategories);
            //Update view with db loading.
        }
        else if (input == "2")
        {
            FetchAllEmployees();
        }
        else if (input == "3")
        {
            internalState = StaffViewState.CreateEmployee;
            WriteText(creationPrompts[0], true);
            WriteCancel();
            WriteQuit();
            inputHandler.ListenForInput();
        }
        else
        {
            ShowEntry();
            WriteQuit();
            inputHandler.ListenForInput();
        }
    }

    private void ShowCreateEmployee(string input)
    {
        switch (createStep)
        {
            case 0:
                newStaff.FullName = input;
                break;
            case 1:
                if (int.TryParse(input, out int id))
                {

                    if (currentPositions == null || currentPositions.Count == 0)
                    {
                        FetchAllCategories(OnAllCategoriesCacheIds);
                    }

                    if (categoryIDs.Contains(id))
                    {
                        newStaff.PositionsId = id;
                    }
                    else
                    {
                        WriteText($"Invalid number! {creationPrompts[1]}", true);
                        WriteCancel();
                        inputHandler.ListenForInput();
                        return;
                    }
                }
                else
                {
                    WriteText($"Invalid number! {creationPrompts[1]}", true);
                    WriteCancel();
                    inputHandler.ListenForInput();
                    return;
                }
                break;
        }

        if (createStep < creationPrompts.Length)
        {
            ++createStep;
            WriteText(creationPrompts[createStep], false);
            WriteCancel();
        }
        else
        {
            ConfirmCreateStaff(input);
        }

        inputHandler.ListenForInput();
    }
    #endregion

    #region  User Choise
    private void ShowCategories(string positions)
    {
        internalState = StaffViewState.SelectCategory;
        WriteText(instructionPrompts[0], true);
        WriteText(positions, false);
        inputHandler.ListenForInput();
    }

    private void SelectCategory(string category)
    {
        if (int.TryParse(category, out int id))
        {
            if (categoryIDs.Contains(id))
            {
                //display db loading..
                FetchAllEmployeesOnPosition(id);
                return;
            }
        }
        ShowCategories(positions!);
    }

    private void ConfirmCreateStaff(string input)
    {
        if (input == "y")
        {
            SaveStaffToDB();
        }
        else if (input == "n")
        {
            ShowEntry();
            WriteText("Failed to add staff", false);
            WriteQuit();
            inputHandler.ListenForInput();
            return;
        }

        ResetAddStaff();
    }
    #endregion

    #region DB Calls
    private void FetchAllCategories(Action<ReadResult<Position>> receiver)
    {
        var query = QueryBuilder.QueryAllPositions();
        OnStateDataUpdate?.Invoke(new ReadRequest<Position>
        {
            OnDbResult = p => receiver((ReadResult<Position>)p),
            QueryFunc = query,
        });
    }
    private void FetchAllEmployeesOnPosition(int positionID)
    {
        var query = QueryBuilder.QueryStaffOnPosition(positionID);
        OnStateDataUpdate?.Invoke(new ReadRequest<Staff>
        {
            OnDbResult = s => OnStaff((ReadResult<Staff>)s),
            QueryFunc = query,
        });
    }

    private void FetchAllEmployees()
    {
        var query = QueryBuilder.QueryAllStaff();
        OnStateDataUpdate?.Invoke(new ReadRequest<Staff>
        {
            OnDbResult = s => OnStaff((ReadResult<Staff>)s),
            QueryFunc = query,
        });
    }
    private void SaveStaffToDB()
    {
        OnStateDataUpdate?.Invoke(new WriteRequest<Staff>
        {
            OnDbResult = w => StaffAdded((WriteResult)w),
            Data = newStaff,
            InteractionType = DBInteractionType.Create,
        });
    }
    #endregion

    #region DB Returns
    private void OnAllCategories(ReadResult<Position> positionsResult)
    {
        if (positionsResult.StatusCode == StatusCode.Success)
        {
            categoryIDs.Clear();
            var sb = new StringBuilder();
            foreach (var p in positionsResult.ResultList)
            {
                categoryIDs.Add(p.Id);
                sb.AppendLine($"Id {p.Id}, Position {p.Position1}");
            }
            positions = sb.ToString();
            ShowCategories(positions);
        }
        else
        {
            ShowEntry();
            WriteText("Could not fetch positions due to error", false);
            WriteQuit();
            inputHandler.ListenForInput();
        }
    }
    private void OnAllCategoriesCacheIds(ReadResult<Position> positionsResult)
    {
        if (positionsResult.StatusCode == StatusCode.Success)
        {
            categoryIDs.Clear();
            foreach (var p in positionsResult.ResultList)
                categoryIDs.Add(p.Id);
        }
    }
    private void OnStaff(ReadResult<Staff> staffresult)
    {
        if (staffresult.StatusCode == StatusCode.Success)
        {
            var sb = new StringBuilder();
            foreach (var s in staffresult.ResultList)
            {
                sb.AppendLine($"Name {s.FullName}, position ID {s.Id}");
            }
            string staff = sb.ToString();
            ShowAllStaff(staff);
        }
        else
        {
            ShowEntry();
            WriteText("Could not fetch employees due to error.", false);
            WriteQuit();
            inputHandler.ListenForInput();
        }
    }
    private void StaffAdded(WriteResult writeResult)
    {
        internalState = StaffViewState.Entry;

        if (writeResult.AffectedRows > 0)
            WriteText("Staff saved!\n\n" + entryPageInstructions, true);
        else
            WriteText("Staff could not be saved! \n\n" + entryPageInstructions, true);
    }
    #endregion

    private void ResetAddStaff()
    {
        createStep = 0;
        newStaff = new();
    }
}
