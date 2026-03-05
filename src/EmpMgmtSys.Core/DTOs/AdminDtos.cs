using System.ComponentModel.DataAnnotations;
using EmpMgmtSys.Core.Enums;

namespace EmpMgmtSys.Core.DTOs;

public class UpdateSalaryDto
{
    [Required]
    public decimal Salary { get; set; }
}

public class UpdateRoleDto
{
    [Required]
    public UserRole Role { get; set; }
}

public class ApprovalActionDto
{
    [Required]
    public ApprovalStatus Status { get; set; }
    public string? Remarks { get; set; }
}

public class AttendanceReportDto
{
    public int UserId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public int TotalDaysWorked { get; set; }
    public double TotalHoursWorked { get; set; }
    public double AvgHoursPerDay { get; set; }
    public int LateArrivals { get; set; }
}

public class UserSearchDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
