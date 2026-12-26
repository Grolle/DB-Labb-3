using System.Text.RegularExpressions;
using Labb_3_Anropa_Databas.DTO.Student_Data;
using Labb_3_Anropa_Databas.Enums;

namespace Labb_3_Anropa_Databas.View.ViewStudent;

public class StudentCreationPage
{
    private class StudentData
    {
        public string? FirstName;
        public string? LastName;
        public string? IdentityNr;
        public int ClassID;
    }
    #region Events
    public Action? OnWriteCancel;
    public Action? OnCancel;
    public Action<int>? CheckClassId;
    public Action<StudentSaveData>? SaveStudent;
    #endregion

    private int cachedClassID;
    private int step = 0;
    private readonly string[] creationPrompts =
    [
        "Please type in first name:",
        "Please type in last name:",
        "Please type in identity nr:",
        "Please type in class ID:"
    ];

    private StudentData? student;

    /// <summary>
    /// Resets the form and starts creating a new student.
    /// </summary>
    public void Start()
    {
        step = 0;
        cachedClassID = 0;
        student = new();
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
    /// Handles one step of the student creation form.
    /// </summary>
    private void BuildStudent(string input)
    {
        bool validated;
        switch (step)
        {
            case 0:
            case 1:

                validated = ValidateName(input);

                if (!validated)
                {
                    Console.Clear();
                    PrintOptions();
                    return;
                }

                if (step == 0)
                    student!.FirstName = input;
                else
                    student!.LastName = input;

                break;
            case 2:
                validated = ValidateIdNumber(input);

                if (!validated)
                {
                    Console.Clear();
                    Console.WriteLine("Incorrect Id number, follow correct formula.");
                    PrintOptions();
                    return;
                }
                else
                    student!.IdentityNr = input;

                break;
            case 3:
                if (int.TryParse(input, out int id))
                {
                    cachedClassID = id;
                    CheckClassId?.Invoke(id);
                    return;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Class ID can only be numbers.");
                    PrintOptions();
                    return;
                }
        }

        step++;

        if (step < creationPrompts.Length)
        {
            Console.Clear();
            PrintOptions();
        }
        else
            ShowConfirmation();

    }

    #region Validators
    /// <summary>
    /// Checks that the name is not empty and contains no digits.
    /// </summary>
    private bool ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        return !name.Any(c => char.IsDigit(c));
    }
    /// <summary>
    /// Checks that the personal identity number has the format YYMMDD-XXXX or YYYYMMDD-XXXX.
    /// </summary>
    private bool ValidateIdNumber(string id)
    {
        return Regex.IsMatch(id, @"^(\d{6}-\d{4}|\d{8}-\d{4})$");
    }
    /// <summary>
    /// Receives the result of the class check and continues or asks for a new ID.
    /// </summary>
    public void ClassIdIsValid(bool isValid)
    {
        if (isValid)
        {
            student!.ClassID = cachedClassID;
            step++;
            Console.Clear();
            ShowConfirmation();
            return;
        }
        else
            Console.WriteLine("Class id you put in does not exist in database..");

        PrintOptions();
    }
    #endregion

    /// <summary>
    /// Shows the result of the save and returns to the menu.
    /// </summary>
    public void StudentAdded(bool success)
    {
        if (success)
            Console.WriteLine("Student saved");
        else
            Console.WriteLine("Student could not be saved!");

        Console.WriteLine("Press any button to go back.");
        Console.ReadKey();
        OnCancel?.Invoke();
    }

    /// <summary>
    /// Shows a summary and lets the user save or cancel.
    /// </summary>
    private void ShowConfirmation()
    {
        string summary = string.Join(Environment.NewLine,
            $"First Name: {student!.FirstName}",
            $"Last Name: {student!.LastName}",
            $"Identity Number: {student!.IdentityNr}",
            $"ClassID: {student!.ClassID}",
            "",
            "Save Student? (y/n)");

        var input = (Console.ReadLine() ?? "").Trim().ToLower();

        if (input == "y")
        {
            StudentSaveData svd = new()
            {
                DbInteractionType = DBInteractionType.Create,
                FirstName = student!.FirstName!,
                LastName = student!.LastName!,
                IdentityNumber = student!.IdentityNr ?? "",
                ClassID = student!.ClassID,
            };

            SaveStudent?.Invoke(svd);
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
}
