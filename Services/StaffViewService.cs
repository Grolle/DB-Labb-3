using System.Text;
using Labb_3_Anropa_Databas.Data;
using Labb_3_Anropa_Databas.DTO;
using Labb_3_Anropa_Databas.DTO.Positions;
using Labb_3_Anropa_Databas.DTO.Staff_Data;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.Models;
using Labb_3_Anropa_Databas.View;

namespace Labb_3_Anropa_Databas.Services;

public class StaffViewService : ViewService
{
    private StaffView? staffView;

    /// <summary>
    /// Wires the staff view's events to the service.
    /// </summary>
    public override void ServeView(AppView view)
    {
        if (view is not StaffView) throw new ArgumentException("Not correct view!");

        staffView = view as StaffView;
        staffView!.OnRequestAllStaffPositions += FetchAllCategories;
        staffView.OnRequestFetchStaffByPositionID += FetchAllEmployeesOnPosition;
        staffView.OnRequestSaveStaff += SaveStaffToDB;
        staffView.OnRequestSortedStaff += FetchSortedStaff;
        staffView.OnRequestValidatePositionID += ValidatePositionID;
        staffView.OnRequestDepartments += FetchDepartments;
        staffView.OnRequestStaffByDepartment += FetchStaffByDepartment;
        staffView!.OnNewView += OnNewView;
    }

    /// <summary>
    /// Fetches all positions and sends them to the staff view.
    /// </summary>
    private void FetchAllCategories() => FetchAllCategories(OnAllCategories);

    #region DB Calls
    /// <summary>
    /// Fetches all positions and sends the result to the specified receiver.
    /// </summary>
    private void FetchAllCategories(Action<DbReadResult<Position>> receiver)
    {
        var query = QueryBuilder.QueryAllPositions();
        OnStateDataUpdate?.Invoke(new DbReadRequest<Position>
        {
            OnDbResult = p => receiver((DbReadResult<Position>)p),
            QueryFunc = query,
        });
    }
    /// <summary>
    /// Fetches staff for a position.
    /// </summary>
    private void FetchAllEmployeesOnPosition(int positionID)
    {
        var query = QueryBuilder.QueryStaffOnPosition(positionID);
        OnStateDataUpdate?.Invoke(new DbReadRequest<Staff>
        {
            OnDbResult = s => OnStaffOnPosition((DbReadResult<Staff>)s),
            QueryFunc = query,
        });
    }

    /// <summary>
    /// Fetches all departments with employee counts.
    /// </summary>
    private void FetchDepartments()
    {
        var query = QueryBuilder.QueryAllDepartments();
        OnStateDataUpdate?.Invoke(new DbReadRequest<Department>
        {
            OnDbResult = d => OnDepartments((DbReadResult<Department>)d),
            QueryFunc = query,
        });
    }

    /// <summary>
    /// Fetches staff in a department.
    /// </summary>
    private void FetchStaffByDepartment(int departmentID)
    {
        var query = QueryBuilder.QueryStaffByDepartment(departmentID);
        OnStateDataUpdate?.Invoke(new DbReadRequest<Staff>
        {
            OnDbResult = s => OnStaffByDepartment((DbReadResult<Staff>)s),
            QueryFunc = query,
        });
    }

    /// <summary>
    /// Fetches all staff.
    /// </summary>
    private void FetchAllEmployees()
    {
        var query = QueryBuilder.QueryAllStaff();
        OnStateDataUpdate?.Invoke(new DbReadRequest<Staff>
        {
            OnDbResult = s => OnStaff((DbReadResult<Staff>)s),
            QueryFunc = query,
        });
    }
    /// <summary>
    /// Saves a new staff member in the database.
    /// </summary>
    private void SaveStaffToDB(StaffSaveData staffData)
    {
        Staff staff = new()
        {
            PositionsId = staffData.PositionID,
            FirstName = staffData.FirstName,
            LastName = staffData.LastName,
            StartDate = DateOnly.FromDateTime(DateTime.Now.Date),//we'll just assume that they get hired on the spot because my menu currently does not support adding date.
        };
        OnStateDataUpdate?.Invoke(new DbWriteRequest<Staff>
        {
            OnDbResult = s => StaffAdded((DbWriteResult)s),
            Data = staff,
            InteractionType = DBInteractionType.Create,
        });
    }

    /// <summary>
    /// Fetches all staff with the specified sorting.
    /// </summary>
    private void FetchSortedStaff(EntitySorting sorting)
    {
        var sort = EntitySortingHelper.EvaluateSorting(sorting);
        var query = QueryBuilder.QueryAllStaffOrdered(sort.Item1, !sort.Item2);

        OnStateDataUpdate?.Invoke(new DbReadRequest<Staff>
        {
            OnDbResult = s => OnStaff((DbReadResult<Staff>)s),
            QueryFunc = query
        });
    }
    
    /// <summary>
    /// Checks whether a position with the specified ID exists.
    /// </summary>
    private void ValidatePositionID(int positionID)
    {
        var query = QueryBuilder.QueryPositionOnID(positionID);
        OnStateDataUpdate?.Invoke(new DbReadRequest<Position>
        {
            OnDbResult = p => PositionOnIdResult((DbReadResult<Position>) p),
            QueryFunc = query,
        });
    }
    #endregion

    #region DB Returns
    /// <summary>
    /// Builds the position list and sends it to the staff view.
    /// </summary>
    private void OnAllCategories(DbReadResult<Position> positionsResult)
    {
        List<PositionData> positions = [];
        if (positionsResult.StatusCode == StatusCode.Success)
        {
            foreach (var p in positionsResult.ResultList)
            {
                PositionData data = new()
                {
                    ID = p.Id,
                    Name = p.Position1
                };
                positions.Add(data);
            }
        }
        PositionViewData viewData = new()
        {
            StatusCode = positionsResult.StatusCode,
            PositionsList = positions
        };

        staffView!.SetAllPositions(viewData);
    }
    /// <summary>
    /// Sends the result of the position check to the staff view.
    /// </summary>
    private void PositionOnIdResult(DbReadResult<Position> positionsResult)
    {
        staffView!.PositionIdIsValid(positionsResult.StatusCode);
    }
    /// <summary>
    /// Builds the staff list and sends it to the general staff view.
    /// </summary>
    private void OnStaff(DbReadResult<Staff> staffresult)
    {
        StaffViewData viewData = new()
        {
            StatusCode = staffresult.StatusCode,
            StaffList = BuildStaffList(staffresult)
        };

        staffView!.SetAllStaffSorted(viewData);
    }

    /// <summary>
    /// Builds the staff list and sends it to the view for filtering by position.
    /// </summary>
    private void OnStaffOnPosition(DbReadResult<Staff> staffResult)
    {
        StaffViewData viewData = new()
        {
            StatusCode = staffResult.StatusCode,
            StaffList = BuildStaffList(staffResult)
        };

        staffView!.SetStaffOnPosition(viewData);
    }
    /// <summary>
    /// Sends the result of the staff save to the staff view.
    /// </summary>
    private void StaffAdded(DbWriteResult writeResult)
    {
        staffView!.StaffSaved(writeResult.StatusCode);
    }

    /// <summary>
    /// Builds the department list with employee counts and sends it to the staff view.
    /// </summary>
    private void OnDepartments(DbReadResult<Department> departmentsResult)
    {
        List<DepartmentData> departments = [];
        if (departmentsResult.StatusCode == StatusCode.Success)
        {
            foreach (var d in departmentsResult.ResultList)
            {
                departments.Add(new DepartmentData
                {
                    DepartmentID = d.Id,
                    Name = d.Name,
                    EmployeeCount = d.Positions.Sum(p => p.Staff.Count),
                });
            }
        }

        DepartmentViewData viewData = new()
        {
            StatusCode = departmentsResult.StatusCode,
            DepartmentList = departments,
        };

        staffView!.SetAllDepartments(viewData);
    }

    /// <summary>
    /// Builds the staff list for a department and sends it to the staff view.
    /// </summary>
    private void OnStaffByDepartment(DbReadResult<Staff> staffResult)
    {
        StaffViewData viewData = new()
        {
            StatusCode = staffResult.StatusCode,
            StaffList = BuildStaffList(staffResult),
        };

        staffView!.SetStaffByDepartment(viewData);
    }

    /// <summary>
    /// Maps the database's staff rows to DTO objects.
    /// </summary>
    private static List<StaffData> BuildStaffList(DbReadResult<Staff> staffResult)
    {
        List<StaffData> staffData = [];
        if (staffResult.StatusCode == StatusCode.Success)
        {
            foreach (var s in staffResult.ResultList)
            {
                staffData.Add(new StaffData
                {
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Position = s.Positions.Position1,
                    PositionID = s.PositionsId,
                });
            }
        }
        return staffData;
    }


    #endregion

}
