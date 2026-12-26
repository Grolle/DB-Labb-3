using System;
using System.Text;
using Labb_3_Anropa_Databas.DTO.Positions;
using Labb_3_Anropa_Databas.DTO.Staff_Data;

namespace Labb_3_Anropa_Databas.View.View_Staff;

public class StaffOccupationViewPage
{

    private readonly string occupationInstruction = "Please type in ID of position you want to see staff under.";

    #region Events
    public Action? OnWriteCancel;
    public Action? OnCancel;
    public Action? OnFetchAllPositions;
    public Action<int>? OnFetchStaffOnPositionID;
    #endregion

    private PositionViewData? positionViewData;

    /// <summary>
    /// Starts the page by fetching all positions.
    /// </summary>
    public void Start()
    {
        FetchAllPositions();
    }

    /// <summary>
    /// Requests all positions from the service.
    /// </summary>
    private void FetchAllPositions()
    {
        OnFetchAllPositions?.Invoke();
    }

    /// <summary>
    /// Shows the instruction, positions and reads the user's input.
    /// </summary>
    private void PrintOptions()
    {
        Console.WriteLine(occupationInstruction);
        PrintPositions();
        OnWriteCancel?.Invoke();
        ListenForInput();
    }

    /// <summary>
    /// Reads input and cancels or validates a position ID.
    /// </summary>
    private void ListenForInput()
    {
        string userInput = Console.ReadLine() ?? "";
        string inputTL = userInput.Trim().ToLower();

        if (inputTL == "c")
        {
            OnCancel?.Invoke();
            return;
        }

        CheckPositionID(inputTL);
    }

    /// <summary>
    /// Prints all positions with ID and name.
    /// </summary>
    private void PrintPositions()
    {
        StringBuilder sb = new();
        foreach (var p in positionViewData!.PositionsList!)
        {
            sb.AppendLine($"ID : {p.ID}, Position Name : {p.Name}");
        }

        string info = sb.ToString();
        Console.WriteLine(info);
    }

    /// <summary>
    /// Checks that the position ID exists and requests staff for the position.
    /// </summary>
    private void CheckPositionID(string id)
    {
        if (int.TryParse(id, out int val))
        {
            var exist = positionViewData!.PositionsList!.Any(p => p.ID == val);
            if (exist) FetchStaffByPositionID(val);
            else
            {
                Console.Clear();
                PrintOptions();
            }
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Please type in a number for position ID.");
            OnWriteCancel?.Invoke();
            ListenForInput();
        }
    }

    /// <summary>
    /// Requests staff for a position.
    /// </summary>
    private void FetchStaffByPositionID(int id)
    {
        OnFetchStaffOnPositionID?.Invoke(id);
    }

    /// <summary>
    /// Shows the staff for a position or an error message.
    /// </summary>
    public void SetStaffOnPosition(StaffViewData staff)
    {
        if (staff.StatusCode == Enums.StatusCode.Success)
        {
            Console.Clear();
            Console.WriteLine($"Staff By Position {staff.StaffList[0].Position}");
            StringBuilder sb = new();
            foreach (var s in staff.StaffList)
            {
                sb.AppendLine($"Name : {s.FirstName} {s.LastName}, Position : {s.Position}");
            }

            Console.WriteLine(sb.ToString());
            Console.WriteLine("Press any key to return to menu.");
            Console.ReadKey();
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Meep Meep could not find any staff on that position.");
        }

        PrintOptions();
    }

    /// <summary>
    /// Receives the positions and displays them, or an error message.
    /// </summary>
    public void SetAllPositions(PositionViewData positions)
    {
        positionViewData = positions;

        if (positions.StatusCode == Enums.StatusCode.Success)
        {
            positionViewData = positions;
            PrintOptions();
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Could not connect to DB to get positions. Press any key to return to menu.");

            Console.ReadKey();

            OnCancel?.Invoke();
        }

    }
}
