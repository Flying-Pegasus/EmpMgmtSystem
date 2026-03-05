using EmpMgmtSys.Core.Enums;

namespace EmpMgmtSys.Core.Models;

public class ApprovalRequest
{
    public int Id { get; set; }
    public ApprovalType ApprovalType { get; set; }
    public int RequestedById { get; set; }
    public int? TargetEntityId { get; set; }
    public string DataJson { get; set; } = string.Empty;
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
    public int? ReviewedById { get; set; }
    public string? ReviewRemarks { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }

    // Navigation
    public string? RequestedByName { get; set; }
    public string? ReviewedByName { get; set; }
}
