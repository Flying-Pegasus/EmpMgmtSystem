using Dapper;
using EmpMgmtSys.Core.Enums;
using EmpMgmtSys.Core.Interfaces;
using EmpMgmtSys.Core.Models;
using EmpMgmtSys.Infrastructure.Data;

namespace EmpMgmtSys.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DapperContext _context;

    public UserRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        const string sql = @"SELECT u.*, d.Name AS DepartmentName 
                             FROM Users u 
                             LEFT JOIN Departments d ON u.DepartmentId = d.Id 
                             WHERE u.Id = @Id";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql = "SELECT * FROM Users WHERE Email = @Email";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        const string sql = @"SELECT u.*, d.Name AS DepartmentName 
                             FROM Users u 
                             LEFT JOIN Departments d ON u.DepartmentId = d.Id 
                             ORDER BY u.FirstName";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<User>(sql);
    }

    public async Task<IEnumerable<User>> GetByDepartmentAsync(int departmentId)
    {
        const string sql = @"SELECT u.*, d.Name AS DepartmentName 
                             FROM Users u 
                             LEFT JOIN Departments d ON u.DepartmentId = d.Id 
                             WHERE u.DepartmentId = @DepartmentId";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<User>(sql, new { DepartmentId = departmentId });
    }

    public async Task<IEnumerable<User>> GetByRoleAsync(UserRole role)
    {
        const string sql = @"SELECT u.*, d.Name AS DepartmentName 
                             FROM Users u 
                             LEFT JOIN Departments d ON u.DepartmentId = d.Id 
                             WHERE u.Role = @Role AND u.Status = @Status
                             ORDER BY u.FirstName";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<User>(sql, new { Role = (int)role, Status = (int)AccountStatus.Active });
    }

    public async Task<IEnumerable<User>> SearchUsersAsync(string? query)
    {
        const string sql = @"SELECT u.Id, u.FirstName + ' ' + u.LastName AS FullName, u.Email, u.Role,
                             d.Name AS DepartmentName
                             FROM Users u 
                             LEFT JOIN Departments d ON u.DepartmentId = d.Id 
                             WHERE u.Status = @Status
                             AND (@Query IS NULL OR u.FirstName LIKE '%' + @Query + '%' 
                                  OR u.LastName LIKE '%' + @Query + '%' 
                                  OR u.Email LIKE '%' + @Query + '%')
                             ORDER BY u.FirstName";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<User>(sql, new { Query = query, Status = (int)AccountStatus.Active });
    }

    public async Task<IEnumerable<User>> GetPendingApprovalsAsync()
    {
        const string sql = @"SELECT u.*, d.Name AS DepartmentName 
                             FROM Users u 
                             LEFT JOIN Departments d ON u.DepartmentId = d.Id 
                             WHERE u.Status = @Status";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<User>(sql, new { Status = (int)AccountStatus.PendingApproval });
    }

    public async Task<int> CreateAsync(User user)
    {
        const string sql = @"INSERT INTO Users (Email, PasswordHash, FirstName, LastName, Phone, Role, Status, DepartmentId, JobTitle, Salary, DateOfJoining, ProfileImageUrl, CreatedAt, UpdatedAt)
                             VALUES (@Email, @PasswordHash, @FirstName, @LastName, @Phone, @Role, @Status, @DepartmentId, @JobTitle, @Salary, @DateOfJoining, @ProfileImageUrl, @CreatedAt, @UpdatedAt);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleAsync<int>(sql, user);
    }

    public async Task UpdateAsync(User user)
    {
        const string sql = @"UPDATE Users SET FirstName = @FirstName, LastName = @LastName, Phone = @Phone, 
                             DepartmentId = @DepartmentId, JobTitle = @JobTitle, Role = @Role, Salary = @Salary,
                             UpdatedAt = @UpdatedAt WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, user);
    }

    public async Task UpdateStatusAsync(int userId, AccountStatus status)
    {
        const string sql = "UPDATE Users SET Status = @Status, UpdatedAt = GETUTCDATE() WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = userId, Status = (int)status });
    }

    public async Task UpdatePasswordAsync(int userId, string passwordHash)
    {
        const string sql = "UPDATE Users SET PasswordHash = @PasswordHash, UpdatedAt = GETUTCDATE() WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = userId, PasswordHash = passwordHash });
    }

    public async Task UpdateRoleAsync(int userId, UserRole role)
    {
        const string sql = "UPDATE Users SET Role = @Role, UpdatedAt = GETUTCDATE() WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = userId, Role = (int)role });
    }

    public async Task UpdateSalaryAsync(int userId, decimal salary)
    {
        const string sql = "UPDATE Users SET Salary = @Salary, UpdatedAt = GETUTCDATE() WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = userId, Salary = salary });
    }

    public async Task<int> GetTotalCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM Users WHERE Status = @Status";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, new { Status = (int)AccountStatus.Active });
    }
}
