using Labb_3_Anropa_Databas.DTO.Staff_Data;

namespace Labb_3_Anropa_Databas.View.View_Staff;

public class StaffCreationPage
{
    private string[] creationPrompts =
    [
        "Please type in first name of employee.",
        "Please type in last name of employee.",
        "Please type in ID of employee position.",
    ];

    private struct StaffData
    {
        public string FirstName;
        public string LastName;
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

    /// <summary>
    /// Resets the form and starts creating a new staff member.
    /// </summary>
    public void Start()
    {
        step = 0;
        staff = new();
        PrintOptions();
    }

    /// <summary>
    /// Shows the current prompt and reads the user's input.
    /// </summary>
    private void PrintOptions()
    {
        Console.WriteLine(creationPrompts[step]);
        OnWriteCancel?.Invoke();

        ListenForInput();
    }

    /// <summary>
    /// Reads input and cancels if the user types C.
    /// </summary>
    private void ListenForInput()
    {
        string userInput = (Console.ReadLine() ?? "").Trim();

        if (userInput.ToLower() == "c")
        {
            OnCancel?.Invoke();
            return;
        }

        BuildStudent(userInput);
    }

    /// <summary>
    /// Handles one step of the staff creation form.
    /// </summary>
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

                staff.FirstName = input;
                break;
            case 1:
                validated = ValidateName(input);

                if (!validated)
                {
                    Console.Clear();
                    PrintOptions();
                    return;
                }

                staff.LastName = input;
                break;
            case 2:
                if (int.TryParse(input, out int val))
                {
                    ValidatePositionID(val);
                    return;
                }

                Console.Clear();
                Console.WriteLine("Please type in a number as position ID.");
                PrintOptions();
                return;
        }

        step++;

        if (step < creationPrompts.Length)
        {
            Console.Clear();
            PrintOptions();
        }
    }

    #region Validators
    /// <summary>
    /// Checks that the name is not empty and contains no digits.
    /// </summary>
    private static bool ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        return !name.Any(c => char.IsDigit(c));
    }

    /// <summary>
    /// Stores the selected position ID and sends it for validation.
    /// </summary>
    private void ValidatePositionID(int id)
    {
        staff.PositionID = id;
        OnValidatePositionID?.Invoke(id);
    }

    /// <summary>
    /// Receives the result of the position check and continues or asks for a new ID.
    /// </summary>
    public void PositionIdValid(bool valid)
    {
        if (valid)
        {
            ShowConfirmation();
            return;
        }

        step = 2;
        Console.Clear();
        Console.WriteLine("Position ID was not valid, please try again.");
        PrintOptions();
    }
    #endregion

    /// <summary>
    /// Shows a summary and lets the user save or cancel.
    /// </summary>
    private void ShowConfirmation()
    {
        string summary = string.Join(Environment.NewLine,
            $"Name: {staff!.FirstName + " " + staff!.LastName}",
            $"Position ID: {staff!.PositionID}",
            "",
            "Save Staff? (y/n)");

        var input = (Console.ReadLine() ?? "").Trim().ToLower();

        if (input == "y")
        {
            StaffSaveData ssd = new()
            {
                DbInteractionType = Enums.DBInteractionType.Create,
                FirstName = staff.FirstName,
                LastName = staff.LastName,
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
    /// <summary>
    /// Shows the result of the save and returns to the menu.
    /// </summary>
    public void StaffAdded(bool success)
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
