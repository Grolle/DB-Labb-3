using System.Text;
using Labb_3_Anropa_Databas.Data;
using Labb_3_Anropa_Databas.DTO.Positions;
using Labb_3_Anropa_Databas.DTO.Staff_Data;
using Labb_3_Anropa_Databas.Enums;
using Labb_3_Anropa_Databas.Models;
using Labb_3_Anropa_Databas.View;

namespace Labb_3_Anropa_Databas.Services;

public class StaffViewService : ViewService
{
    private StaffView? staffView;
    public override void ServeView(AppView view)
    {
        if (view is not StaffView) throw new ArgumentException("Not correct view!");

        staffView = view as StaffView;
        staffView!.OnRequestAllStaffPositions += FetchAllCategories;
        staffView.OnRequestFetchStaffByPositionID += FetchAllEmployeesOnPosition;
        staffView.OnRequestSaveStaff += SaveStaffToDB;
        staffView.OnRequestSortedStaff += FetchSortedStaff;
        staffView.OnRequestValidatePositionID += ValidatePositionID;
        staffView!.OnNewView += OnNewView;
    }

    private void FetchAllCategories() => FetchAllCategories(OnAllCategories);

    #region DB Calls
    private void FetchAllCategories(Action<DbReadResult<Position>> receiver)
    {
        var query = QueryBuilder.QueryAllPositions();
        OnStateDataUpdate?.Invoke(new DbReadRequest<Position>
        {
            OnDbResult = p => receiver((DbReadResult<Position>)p),
            QueryFunc = query,
        });
    }
    private void FetchAllEmployeesOnPosition(int positionID)
    {
        var query = QueryBuilder.QueryStaffOnPosition(positionID);
        OnStateDataUpdate?.Invoke(new DbReadRequest<Staff>
        {
            OnDbResult = s => OnStaff((DbReadResult<Staff>)s),
            QueryFunc = query,
        });
    }

    private void FetchAllEmployees()
    {
        var query = QueryBuilder.QueryAllStaff();
        OnStateDataUpdate?.Invoke(new DbReadRequest<Staff>
        {
            OnDbResult = s => OnStaff((DbReadResult<Staff>)s),
            QueryFunc = query,
        });
    }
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
                    Name = p.Department.Name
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
    private void PositionOnIdResult(DbReadResult<Position> positionsResult)
    {
        staffView!.PositionIdIsValid(positionsResult.StatusCode);
    }
    private void OnStaff(DbReadResult<Staff> staffresult)
    {
        List<StaffData> staffData = [];
        if (staffresult.StatusCode == StatusCode.Success)
        {
            foreach (var s in staffresult.ResultList)
            {
                StaffData data = new()
                {
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Position = s.Positions.Position1,
                    PositionID = s.PositionsId,
                };
                staffData.Add(data);
            }
        }
        StaffViewData viewData = new()
        {
            StatusCode = staffresult.StatusCode,
            StaffList = staffData
        };

        staffView!.SetAllStaffSorted(viewData);
    }
    private void StaffAdded(DbWriteResult writeResult)
    {
        staffView!.StaffSaved(writeResult.StatusCode);
    }


    #endregion

}
