using EmpMgmtSys.Core.Enums;
using EmpMgmtSys.Core.Models;

namespace EmpMgmtSys.Core.Interfaces;

public interface ILeaveRepository
{
    Task<LeaveRequest?> GetByIdAsync(int id);
    Task<IEnumerable<LeaveRequest>> GetByUserIdAsync(int userId);
    Task<IEnumerable<LeaveRequest>> GetAllAsync();
    Task<IEnumerable<LeaveRequest>> GetPendingAsync();
    Task<IEnumerable<LeaveRequest>> GetPendingByApplicantRoleAsync(int role);
    Task<int> CreateAsync(LeaveRequest leave);
    Task UpdateStatusAsync(int id, LeaveStatus status, int approvedById, string? remarks);
    Task<LeaveBalance?> GetBalanceAsync(int userId, int year);
    Task CreateBalanceAsync(LeaveBalance balance);
    Task UpdateBalanceAsync(LeaveBalance balance);
    Task<int> GetPendingCountAsync();
}
