using EmpMgmtSys.Core.Enums;

namespace EmpMgmtSys.Core.Models;

public class LeaveRequest
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public LeaveType LeaveType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
    public int? ApprovedById { get; set; }
    public string? AdminRemarks { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation helpers
    public string? ApplicantName { get; set; }
    public string? ApproverName { get; set; }
    public int TotalDays => (EndDate - StartDate).Days + 1;
}
