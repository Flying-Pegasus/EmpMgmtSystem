namespace EmpMgmtSys.Core.Models;

public class LeaveBalance
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int Year { get; set; }
    public int CasualLeaves { get; set; } = 12;
    public int SickLeaves { get; set; } = 12;
    public int EarnedLeaves { get; set; } = 15;
    public int CasualUsed { get; set; }
    public int SickUsed { get; set; }
    public int EarnedUsed { get; set; }
}
