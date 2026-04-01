using EmpMgmtSys.Core.Enums;
using EmpMgmtSys.Core.Models;

namespace EmpMgmtSys.Core.Interfaces;

public interface IApprovalRepository
{
    Task<ApprovalRequest?> GetByIdAsync(int id);
    Task<IEnumerable<ApprovalRequest>> GetPendingAsync();
    Task<IEnumerable<ApprovalRequest>> GetAllAsync();
    Task<IEnumerable<ApprovalRequest>> GetByTypeAsync(ApprovalType type);
    Task<IEnumerable<ApprovalRequest>> GetByRequesterAsync(int userId);
    Task<IEnumerable<ApprovalRequest>> GetProfileEditsByUserIdAsync(int userId);
    Task<IEnumerable<ApprovalRequest>> GetDepartmentEditsAsync(int departmentId);
    Task<int> CreateAsync(ApprovalRequest request);
    Task UpdateStatusAsync(int id, ApprovalStatus status, int reviewedById, string? remarks);
    Task<int> GetPendingCountAsync();
}
