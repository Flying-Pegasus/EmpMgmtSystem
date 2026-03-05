using Dapper;
using EmpMgmtSys.Core.Enums;
using EmpMgmtSys.Core.Interfaces;
using EmpMgmtSys.Core.Models;
using EmpMgmtSys.Infrastructure.Data;

namespace EmpMgmtSys.Infrastructure.Repositories;

public class LeaveRepository : ILeaveRepository
{
    private readonly DapperContext _context;

    public LeaveRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<LeaveRequest?> GetByIdAsync(int id)
    {
        const string sql = @"SELECT lr.*, 
                             u1.FirstName + ' ' + u1.LastName AS ApplicantName,
                             u2.FirstName + ' ' + u2.LastName AS ApproverName
                             FROM LeaveRequests lr
                             LEFT JOIN Users u1 ON lr.UserId = u1.Id
                             LEFT JOIN Users u2 ON lr.ApprovedById = u2.Id
                             WHERE lr.Id = @Id";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<LeaveRequest>(sql, new { Id = id });
    }

    public async Task<IEnumerable<LeaveRequest>> GetByUserIdAsync(int userId)
    {
        const string sql = @"SELECT lr.*, 
                             u2.FirstName + ' ' + u2.LastName AS ApproverName
                             FROM LeaveRequests lr
                             LEFT JOIN Users u2 ON lr.ApprovedById = u2.Id
                             WHERE lr.UserId = @UserId 
                             ORDER BY lr.CreatedAt DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<LeaveRequest>(sql, new { UserId = userId });
    }

    public async Task<IEnumerable<LeaveRequest>> GetAllAsync()
    {
        const string sql = @"SELECT lr.*, 
                             u1.FirstName + ' ' + u1.LastName AS ApplicantName,
                             u2.FirstName + ' ' + u2.LastName AS ApproverName
                             FROM LeaveRequests lr
                             LEFT JOIN Users u1 ON lr.UserId = u1.Id
                             LEFT JOIN Users u2 ON lr.ApprovedById = u2.Id
                             ORDER BY lr.CreatedAt DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<LeaveRequest>(sql);
    }

    public async Task<IEnumerable<LeaveRequest>> GetPendingAsync()
    {
        const string sql = @"SELECT lr.*, 
                             u1.FirstName + ' ' + u1.LastName AS ApplicantName
                             FROM LeaveRequests lr
                             LEFT JOIN Users u1 ON lr.UserId = u1.Id
                             WHERE lr.Status = @Status 
                             ORDER BY lr.CreatedAt";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<LeaveRequest>(sql, new { Status = (int)LeaveStatus.Pending });
    }

    public async Task<int> CreateAsync(LeaveRequest leave)
    {
        const string sql = @"INSERT INTO LeaveRequests (UserId, LeaveType, StartDate, EndDate, Reason, Status, CreatedAt, UpdatedAt)
                             VALUES (@UserId, @LeaveType, @StartDate, @EndDate, @Reason, @Status, @CreatedAt, @UpdatedAt);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleAsync<int>(sql, leave);
    }

    public async Task UpdateStatusAsync(int id, LeaveStatus status, int approvedById, string? remarks)
    {
        const string sql = @"UPDATE LeaveRequests SET Status = @Status, ApprovedById = @ApprovedById, 
                             AdminRemarks = @Remarks, UpdatedAt = GETUTCDATE() WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = id, Status = (int)status, ApprovedById = approvedById, Remarks = remarks });
    }

    public async Task<LeaveBalance?> GetBalanceAsync(int userId, int year)
    {
        const string sql = "SELECT * FROM LeaveBalances WHERE UserId = @UserId AND Year = @Year";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<LeaveBalance>(sql, new { UserId = userId, Year = year });
    }

    public async Task CreateBalanceAsync(LeaveBalance balance)
    {
        const string sql = @"INSERT INTO LeaveBalances (UserId, Year, CasualLeaves, SickLeaves, EarnedLeaves, CasualUsed, SickUsed, EarnedUsed)
                             VALUES (@UserId, @Year, @CasualLeaves, @SickLeaves, @EarnedLeaves, @CasualUsed, @SickUsed, @EarnedUsed)";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, balance);
    }

    public async Task UpdateBalanceAsync(LeaveBalance balance)
    {
        const string sql = @"UPDATE LeaveBalances SET CasualUsed = @CasualUsed, SickUsed = @SickUsed, 
                             EarnedUsed = @EarnedUsed WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, balance);
    }

    public async Task<IEnumerable<LeaveRequest>> GetPendingByApplicantRoleAsync(int role)
    {
        const string sql = @"SELECT lr.*, 
                             u1.FirstName + ' ' + u1.LastName AS ApplicantName
                             FROM LeaveRequests lr
                             LEFT JOIN Users u1 ON lr.UserId = u1.Id
                             WHERE lr.Status = @Status AND u1.Role = @Role
                             ORDER BY lr.CreatedAt";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<LeaveRequest>(sql, new { Status = (int)LeaveStatus.Pending, Role = role });
    }

    public async Task<int> GetPendingCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM LeaveRequests WHERE Status = @Status";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, new { Status = (int)LeaveStatus.Pending });
    }
}
