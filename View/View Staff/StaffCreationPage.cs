using Labb_3_Anropa_Databas.DTO.Staff_Data;

namespace Labb_3_Anropa_Databas.View.View_Staff;

public class StaffCreationPage
{
    private string[] creationPrompts =
    [
        "Please type in full name of employee.",
        "Please type in ID of employee position.",
    ];

    private struct StaffData
    {
        public string FullName;
        public int PositionID;
    }

    #region Events
    public Action? OnWriteCancel;
    public Action? OnCancel;
    public Action<int>? OnValidatePositionID;
    public Action<StaffSaveData>? OnSaveStaff;
    #endregion

    private int step;
    private StaffData staff;

    public void Start()
    {
        step = 0;
        staff = new();
        PrintOptions();
    }

    private void PrintOptions()
    {
        Console.WriteLine(creationPrompts[step]);
        OnWriteCancel?.Invoke();

        ListenForInput();
    }

    private void ListenForInput()
    {
        string userInput = Console.ReadLine() ?? "";
        BuildStudent(userInput);
    }

    private void BuildStudent(string input)
    {
        bool validated;
        switch (step)
        {
            case 0:
                validated = ValidateName(input);

                if (!validated)
                {
                    Console.Clear();
                    PrintOptions();
                    return;
                }

                staff.FullName = input;
                break;
            case 1:
                if (int.TryParse(input, out int val))
                    ValidatePositionID(val);
                else
                {
                    Console.Clear();
                    Console.WriteLine("Please type in a number as position ID.");
                    ListenForInput();
                    return;
                }
                break;
        }

        step++;

        if (step < creationPrompts.Length)
        {
            Console.Clear();
            PrintOptions();
        }
    }


    #region Validators
    private static bool ValidateName(string name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        return !int.TryParse(name, out int val);
    }

    private void ValidatePositionID(int id)
    {
        staff.PositionID = id;
        OnValidatePositionID?.Invoke(id);
    }

    public void PositionIdValid(bool valid)
    {
        if (valid) ShowConfirmation();
        else
        {
            step = 1;
            Console.Clear();
            Console.WriteLine("Position ID was not valid, please try again.");
            OnCancel?.Invoke();
            ListenForInput();
        }
    }
    #endregion

    private void ShowConfirmation()
    {
        string summary = string.Join(Environment.NewLine,
            $"Name: {staff!.FullName}",
            $"Position ID: {staff!.PositionID}",
            "",
            "Save Student? (y/n)");

        var input = Console.ReadLine() ?? "";

        if (input == "y")
        {
            StaffSaveData ssd = new()
            {   
                DbInteractionType = Enums.DBInteractionType.Create,
                FullName = staff.FullName,
                PositionID = staff.PositionID,
            };

            OnSaveStaff?.Invoke(ssd);
        }
        else if (input == "n")
        {
            OnCancel?.Invoke();
        }
        else
        {
            Console.Clear();
            ShowConfirmation();
        }
            
    }
    #region Data Requests

    #endregion

    #region Receieve Data
    private void StaffAdded(bool success)
    {
        if (success)
            Console.WriteLine("Staff saved!");
        else
            Console.WriteLine("Staff could not be saved!");

        Console.WriteLine("Press any button to return to main menu.");

        Console.ReadKey();

        OnCancel?.Invoke();
    }
    #endregion
}
