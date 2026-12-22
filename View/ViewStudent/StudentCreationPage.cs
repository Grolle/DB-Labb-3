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

    public void Start()
    {
        student = new();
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
            case 1:

                validated = ValidateStudentName(input);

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
    private bool ValidateStudentName(string name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        return !int.TryParse(name, out int val);
    }
    private bool ValidateIdNumber(string id)
    {
        string onlyNum = Regex.Replace(id, @"[^0-9]", "");
        string noNum = Regex.Replace(id, @"[0-9]", "");
        
        if (onlyNum.Length == 10 || onlyNum.Length == 12)
        {
            if (noNum.Length == 1 && noNum == "-")
                return true;
        }

        return false;
    }
    public void ClassIdIsValid(bool isValid)
    {
        if (isValid)
        {
            student!.ClassID = cachedClassID;
            step++;
            Console.Clear();
        }
        else
            Console.WriteLine("Class id you put in does not exist in database..");

        PrintOptions();
    }
    #endregion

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

    private void ShowConfirmation()
    {
        string summary = string.Join(Environment.NewLine,
            $"First Name: {student!.FirstName}",
            $"Last Name: {student!.LastName}",
            $"Identity Number: {student!.IdentityNr}",
            $"ClassID: {student!.ClassID}",
            "",
            "Save Student? (y/n)");

        var input = Console.ReadLine() ?? "";

        if (input == "y")
        {
            StudentSaveData svd = new()
            {
                DbInteractionType = DBInteractionType.Create,
                FirstName = student!.FirstName!,
                LastName = student!.LastName!,
                IdentityNumber = student!.IdentityNr,
                ClassID = student!.ClassID,
            };
            
            SaveStudent?.Invoke(svd);
        }
        else if (input == "n")
        {
            OnCancel?.Invoke();
        }
        else
            ShowConfirmation();        
    }
}
