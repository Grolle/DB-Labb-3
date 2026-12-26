using System;
using System.Text;
using Labb_3_Anropa_Databas.DTO.Staff_Data;
using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.View.View_Staff;

public class StaffGeneralViewPage
{
    private readonly string[] filterPrompts = [
        string.Join(Environment.NewLine,
        "Menu Options",
        "1. Order by first name",
        "2. Order by last name"),
        string.Join(Environment.NewLine,
        "Menu Options",
        "1. Order by ascending",
        "2. Order by descending"),
    ];

    #region Events
    public Action? OnWriteCancel;
    public Action? OnCancel;
    public Action<EntitySorting>? OnFetchStaff;
    #endregion

    private int step = 0;
    private bool sortOnFirstName;
    private bool orderByDesc;


    /// <summary>
    /// Starts the general staff view with sorting choices.
    /// </summary>
    public void Start()
    {
        step = 0;
        PrintOptions();
    }

    /// <summary>
    /// Shows the current prompt and reads the user's input.
    /// </summary>
    private void PrintOptions()
    {
        Console.WriteLine(filterPrompts[step]);
        OnWriteCancel?.Invoke();
        ListenForInput();
    }

    /// <summary>
    /// Reads input and handles cancel or sorting choices.
    /// </summary>
    private void ListenForInput()
    {
        string input = UserInput();

        if (input == "c")
        {
            OnCancel?.Invoke();
            return;
        }

        if (step < filterPrompts.Length)
        {
            FilterStaff(input);
        }
        else
        {
            OnCancel?.Invoke();
        }
    }

    /// <summary>
    /// Handles the choice of sort field and sort direction.
    /// </summary>
    private void FilterStaff(string input)
    {
        bool validated = ValidateInput(input);

        if (!validated)
        {
            Console.Clear();
            Console.WriteLine("Please type in a valid choice.");
            PrintOptions();
            return;
        }

        switch (step)
        {
            case 0:
                sortOnFirstName = input == "1";
                break;
            case 1:
                orderByDesc = input == "2";
                break;
        }

        step++;

        if (step < filterPrompts.Length)
        {
            Console.Clear();
            PrintOptions();
        }
        else
            RequestStaff();

    }
    #region Data requests
    /// <summary>
    /// Translates the sorting choices and requests sorted staff.
    /// </summary>
    private void RequestStaff()
    {
        EntitySorting sorting;

        if (sortOnFirstName && orderByDesc)
            sorting = EntitySorting.FirstName_Desc;
        else if (!sortOnFirstName && orderByDesc)
            sorting = EntitySorting.LastName_Desc;
        else if (sortOnFirstName && !orderByDesc)
            sorting = EntitySorting.FirstName_Asc;
        else
            sorting = EntitySorting.LastName_Asc;

        OnFetchStaff?.Invoke(sorting);
    }
    #endregion

    #region Data Receive
    /// <summary>
    /// Shows the staff list and waits for a key press before returning to the menu.
    /// </summary>
    public void DisplayStaff(StaffViewData staff)
    {
        if (staff.StatusCode != StatusCode.Success)
        {
            Console.Clear();
            Console.WriteLine("Error accessing staff, press any button to return to menu.");
            Console.ReadKey();
            OnCancel?.Invoke();
            return;
        }

        StringBuilder sb = new();
        foreach (var s in staff.StaffList)
        {
            sb.AppendLine($"Name : {s.FirstName} {s.LastName}, Position : {s.Position}");
        }
        string staffInfo = sb.ToString();

        Console.Clear();
        Console.WriteLine(staffInfo);
        Console.WriteLine("Press any button to return to menu.");
        Console.ReadKey();
        OnCancel?.Invoke();
    }
    #endregion

    /// <summary>
    /// Reads and normalizes the user's input.
    /// </summary>
    private static string UserInput()
    {
        string userInput = Console.ReadLine() ?? "";

        string userInputTL = userInput.Trim().ToLower();
        return userInputTL;
    }

    /// <summary>
    /// Checks that the choice is 1 or 2.
    /// </summary>
    private static bool ValidateInput(string input) => input == "1" || input == "2";


}
