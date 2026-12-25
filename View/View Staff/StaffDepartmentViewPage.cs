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


    public void Start()
    {
        Console.Clear();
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
        string input = Console.ReadLine() ?? "";
        string inputTL = input.Trim().ToLower();

        if (input == "c")
        {
            OnCancel?.Invoke();
            return;
        }
        else if(step == 2)
        {
            ListenForInput();
        }

        BuildPage(inputTL);
    }

    private void BuildPage(string input)
    {
        switch (step)
        {
            case 0:
                RequestDepartmentData();
                break;
            case 1:
                bool success = ValidateDepartmentID(input);
                if (success)
                {
                    RequestStaffByDepartment(int.Parse(input));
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

        ++step;
    }

    private bool ValidateDepartmentID(string id)
    {
        if (int.TryParse(id, out int val))
        {
            if (cachedDepartmenData!.DepartmentList!.Any(d => d.DepartmentID == val))
                return true;
        }

        return false;
    }

    private void PrintDepartInformation(IReadOnlyList<DepartmentData>? departments)
    {
        if (departments == null)
        {
            Console.WriteLine("No people employed inside this department, meep meep.");
            Start();
        }
        else
        {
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
    }

    private void PrintStaffByDepartment(IReadOnlyList<StaffData> staffData)
    {
        StringBuilder sb = new();

        Console.WriteLine($"Staff working at {cachedDepartmenData?.DepartmentList[0].Name}");
        foreach (var s in staffData)
        {
            sb.AppendLine($"Name {s.FirstName} {s.LastName}, Position {s.Position}");
        }

        string staffInformation = sb.ToString();
        Console.Clear();
        Console.WriteLine(staffInformation);
        OnWriteCancel?.Invoke();
        ListenForInput();
    }

    #region Fetch Data
    private void RequestDepartmentData() => OnFetchDepartments?.Invoke();
    private void RequestStaffByDepartment(int depID) => OnFetchStaffByDepartment?.Invoke(depID);
    #endregion

    #region Receive Data
    public void SetDepartmentData(DepartmentViewData dvd)
    {
        cachedDepartmenData = dvd;
        PrintDepartInformation(dvd.DepartmentList);
    }
    public void SetStaffByDepartment(StaffViewData svd)
    {
        PrintStaffByDepartment(svd.StaffList);
    }
    #endregion


}
