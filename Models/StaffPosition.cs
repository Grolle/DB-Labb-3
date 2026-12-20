using System;

namespace Labb_3_Anropa_Databas.Models;

public partial class StaffPosition
{
    public int StaffID { get; set; }

    public int PositionsId { get; set; }

    public string StaffFullName { get; set; } = null!;

    public string PositionName { get; set; }= null!;
}
