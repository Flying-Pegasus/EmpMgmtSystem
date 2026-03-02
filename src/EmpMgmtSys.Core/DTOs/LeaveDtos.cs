using System.ComponentModel.DataAnnotations;
using EmpMgmtSys.Core.Enums;

namespace EmpMgmtSys.Core.DTOs;

public class LeaveRequestDto
{
    [Required]
    public LeaveType LeaveType { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    public string Reason { get; set; } = string.Empty;
}

public class LeaveActionDto
{
    [Required]
    public LeaveStatus Status { get; set; }
    public string? AdminRemarks { get; set; }
}
