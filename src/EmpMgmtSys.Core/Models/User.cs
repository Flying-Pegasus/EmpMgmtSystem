using EmpMgmtSys.Core.Enums;

namespace EmpMgmtSys.Core.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Employee;
    public AccountStatus Status { get; set; } = AccountStatus.PendingApproval;
    public int? DepartmentId { get; set; }
    public string? JobTitle { get; set; }
    public decimal Salary { get; set; }
    public DateTime DateOfJoining { get; set; }
    public string? ProfileImageUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation helpers (not mapped by Dapper directly)
    public string FullName => $"{FirstName} {LastName}";
    public string? DepartmentName { get; set; }
}
