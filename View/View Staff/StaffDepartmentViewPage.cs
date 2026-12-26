using System;
using System.Text;
using Labb_3_Anropa_Databas.DTO;
using Labb_3_Anropa_Databas.DTO.Staff_Data;
using Labb_3_Anropa_Databas.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace Labb_3_Anropa_Databas.View.View_Staff;

public class StaffDepartmentViewPage
{

    #region Events
    public Action? OnFetchDepartments;
    public Action<int>? OnFetchStaffByDepartment;
    public Action? OnCancel;
    public Action? OnWriteCancel;
    #endregion

    private readonly string[] filterPrompts = [
        "Press any button to print departments.",
        "Press the ID of the department you want to display staff of."
    ];

    private int step;
    private DepartmentViewData? cachedDepartmenData;
    private DepartmentData? selectedDepartment;


    /// <summary>
    /// Starts the department page and shows the first prompt.
    /// </summary>
    public void Start()
    {
        Console.Clear();
        step = 0;
        selectedDepartment = null;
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
    /// Reads input and handles cancel, department selection or waiting after display.
    /// </summary>
    private void ListenForInput()
    {
        string input = Console.ReadLine() ?? "";
        string inputTL = input.Trim().ToLower();

        if (inputTL == "c")
        {
            OnCancel?.Invoke();
            return;
        }
        else if (step == 2)
        {
            ListenForInput();
            return;
        }

        BuildPage(inputTL);
    }

    /// <summary>
    /// Handles the current step: fetch departments or fetch staff for the selected department.
    /// </summary>
    private void BuildPage(string input)
    {
        switch (step)
        {
            case 0:
                step = 1;
                RequestDepartmentData();
                break;
            case 1:
                bool success = ValidateDepartmentID(input);
                if (success)
                {
                    int departmentID = int.Parse(input);
                    selectedDepartment = cachedDepartmenData!.DepartmentList!.First(d => d.DepartmentID == departmentID);
                    step = 2;
                    RequestStaffByDepartment(departmentID);
                }
                else
                {
                    Console.Clear();
                    PrintOptions();
                }
                break;
            default:
                throw new Exception("we only have two steps to iterate through in this page, you shouldn¨t have ended up here.");
        }
    }

    /// <summary>
    /// Checks that the department ID exists in the fetched list.
    /// </summary>
    private bool ValidateDepartmentID(string id)
    {
        if (int.TryParse(id, out int val))
        {
            if (cachedDepartmenData!.DepartmentList!.Any(d => d.DepartmentID == val))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Prints the departments with employee counts or an error message.
    /// </summary>
    private void PrintDepartInformation(IReadOnlyList<DepartmentData>? departments)
    {
        if (departments == null || departments.Count == 0)
        {
            Console.Clear();
            Console.WriteLine("No departments found.");
            OnCancel?.Invoke();
            return;
        }

        StringBuilder sb = new();
        foreach (var d in departments)
        {
            sb.AppendLine($"Department ID : {d.DepartmentID}, Department Name : {d.Name}, Employee Count : {d.EmployeeCount}");
        }

        string information = sb.ToString();
        Console.Clear();
        Console.WriteLine("Department Information");
        Console.WriteLine(information);
        PrintOptions();
    }

    /// <summary>
    /// Prints the staff for the selected department.
    /// </summary>
    private void PrintStaffByDepartment(IReadOnlyList<StaffData> staffData)
    {
        StringBuilder sb = new();

        foreach (var s in staffData)
        {
            sb.AppendLine($"Name {s.FirstName} {s.LastName}, Position {s.Position}");
        }

        string staffInformation = sb.ToString();
        Console.Clear();
        Console.WriteLine($"Staff working at {selectedDepartment?.Name}");
        Console.WriteLine(staffInformation);
        OnWriteCancel?.Invoke();
        ListenForInput();
    }

    #region Fetch Data
    /// <summary>
    /// Requests all departments from the service.
    /// </summary>
    private void RequestDepartmentData() => OnFetchDepartments?.Invoke();

    /// <summary>
    /// Requests staff for a department.
    /// </summary>
    private void RequestStaffByDepartment(int depID) => OnFetchStaffByDepartment?.Invoke(depID);
    #endregion

    #region Receive Data
    /// <summary>
    /// Receives the department list and displays it, or an error message.
    /// </summary>
    public void SetDepartmentData(DepartmentViewData dvd)
    {
        cachedDepartmenData = dvd;
        if (dvd.StatusCode != Enums.StatusCode.Success || dvd.DepartmentList.Count == 0)
        {
            Console.Clear();
            Console.WriteLine("Could not fetch departments from the database.");
            Console.WriteLine("Press any button to return to menu.");
            Console.ReadKey();
            OnCancel?.Invoke();
            return;
        }

        PrintDepartInformation(dvd.DepartmentList);
    }
    /// <summary>
    /// Receives the staff for a department and displays it, or an error message.
    /// </summary>
    public void SetStaffByDepartment(StaffViewData svd)
    {
        if (svd.StatusCode != Enums.StatusCode.Success)
        {
            Console.Clear();
            Console.WriteLine("No staff found for that department.");
            step = 1;
            PrintOptions();
            return;
        }

        PrintStaffByDepartment(svd.StaffList);
    }
    #endregion


}
