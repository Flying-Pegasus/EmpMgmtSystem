using System.ComponentModel.DataAnnotations;

namespace EmpMgmtSys.Core.DTOs;

public class CreateAnnouncementDto
{
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;
}

public class UpdateProfileDto
{
    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;
    public string? JobTitle { get; set; }
    public int? DepartmentId { get; set; }
}

public class DashboardDto
{
    public int TotalEmployees { get; set; }
    public int TotalDepartments { get; set; }
    public int PendingLeaveRequests { get; set; }
    public int TodayPresent { get; set; }
    public int UnreadMessages { get; set; }
    public int PendingApprovals { get; set; }
}
