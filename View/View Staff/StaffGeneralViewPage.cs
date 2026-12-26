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


    public void Start()
    {
        step = 0;
        PrintOptions();
    }

    private void PrintOptions()
    {
        Console.WriteLine(filterPrompts[step]);
        OnWriteCancel?.Invoke();
        ListenForInput();
    }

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

    private static string UserInput()
    {
        string userInput = Console.ReadLine() ?? "";

        string userInputTL = userInput.Trim().ToLower();
        return userInputTL;
    }

    private static bool ValidateInput(string input) => input == "1" || input == "2";


}
