using EmpMgmtSys.Core.Enums;
using EmpMgmtSys.Core.Models;

namespace EmpMgmtSys.Core.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetAllAsync();
    Task<IEnumerable<User>> GetByDepartmentAsync(int departmentId);
    Task<IEnumerable<User>> GetPendingApprovalsAsync();
    Task<int> CreateAsync(User user);
    Task UpdateAsync(User user);
    Task UpdateStatusAsync(int userId, AccountStatus status);
    Task UpdatePasswordAsync(int userId, string passwordHash);
    Task<int> GetTotalCountAsync();
}
