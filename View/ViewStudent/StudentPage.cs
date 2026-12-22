using System;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;

namespace Labb_3_Anropa_Databas.View;

public class StudentPage
{
    public enum StudentSorting
    {
        FirstName_Asc,
        FirstName_Desc,
        LastName_Asc,
        LastName_Desc
    }

    public Action? OnWriteCancel;
    public Action<StudentSorting>? OnFetchStudents;
    private int step = 0;
    private readonly string[] filterPrompts = [
        string.Join(Environment.NewLine,
        "Menu Options",
        "1. Order by first name",
        "2. Order by last name"),
        string.Join(Environment.NewLine,
        "Menu Options",
        "1. Order by ascending",
        "2. Order by descending")
    ];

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
        string userInput = Console.ReadLine() ?? "";
        FilterStudent(userInput);
    }

    private void FilterStudent(string input)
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
            RequestStudents();

    }

    private bool ValidateInput(string input) => input == "1" || input == "2";

    private void RequestStudents()
    {
        StudentSorting sorting;
        
        if (sortOnFirstName && orderByDesc)
            sorting = StudentSorting.FirstName_Desc;
        else if (!sortOnFirstName && orderByDesc)
            sorting = StudentSorting.LastName_Desc;
        else if (sortOnFirstName && !orderByDesc)
            sorting = StudentSorting.FirstName_Asc;
        else
            sorting = StudentSorting.LastName_Asc;

        OnFetchStudents?.Invoke(sorting);
    }

}
