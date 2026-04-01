using Dapper;
using EmpMgmtSys.Core.Enums;
using EmpMgmtSys.Core.Interfaces;
using EmpMgmtSys.Core.Models;
using EmpMgmtSys.Infrastructure.Data;

namespace EmpMgmtSys.Infrastructure.Repositories;

public class ApprovalRepository : IApprovalRepository
{
    private readonly DapperContext _context;

    public ApprovalRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<ApprovalRequest?> GetByIdAsync(int id)
    {
        const string sql = @"SELECT ar.*,
                             u1.FirstName + ' ' + u1.LastName AS RequestedByName,
                             u2.FirstName + ' ' + u2.LastName AS ReviewedByName
                             FROM ApprovalRequests ar
                             LEFT JOIN Users u1 ON ar.RequestedById = u1.Id
                             LEFT JOIN Users u2 ON ar.ReviewedById = u2.Id
                             WHERE ar.Id = @Id";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<ApprovalRequest>(sql, new { Id = id });
    }

    public async Task<IEnumerable<ApprovalRequest>> GetPendingAsync()
    {
        const string sql = @"SELECT ar.*,
                             u1.FirstName + ' ' + u1.LastName AS RequestedByName
                             FROM ApprovalRequests ar
                             LEFT JOIN Users u1 ON ar.RequestedById = u1.Id
                             WHERE ar.Status = @Status
                             ORDER BY ar.CreatedAt DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<ApprovalRequest>(sql, new { Status = (int)ApprovalStatus.Pending });
    }

    public async Task<IEnumerable<ApprovalRequest>> GetAllAsync()
    {
        const string sql = @"SELECT ar.*,
                             u1.FirstName + ' ' + u1.LastName AS RequestedByName,
                             u2.FirstName + ' ' + u2.LastName AS ReviewedByName
                             FROM ApprovalRequests ar
                             LEFT JOIN Users u1 ON ar.RequestedById = u1.Id
                             LEFT JOIN Users u2 ON ar.ReviewedById = u2.Id
                             ORDER BY ar.CreatedAt DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<ApprovalRequest>(sql);
    }

    public async Task<IEnumerable<ApprovalRequest>> GetByTypeAsync(ApprovalType type)
    {
        const string sql = @"SELECT ar.*,
                             u1.FirstName + ' ' + u1.LastName AS RequestedByName,
                             u2.FirstName + ' ' + u2.LastName AS ReviewedByName
                             FROM ApprovalRequests ar
                             LEFT JOIN Users u1 ON ar.RequestedById = u1.Id
                             LEFT JOIN Users u2 ON ar.ReviewedById = u2.Id
                             WHERE ar.ApprovalType = @Type
                             ORDER BY ar.CreatedAt DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<ApprovalRequest>(sql, new { Type = (int)type });
    }

    public async Task<IEnumerable<ApprovalRequest>> GetByRequesterAsync(int userId)
    {
        const string sql = @"SELECT ar.*,
                             u2.FirstName + ' ' + u2.LastName AS ReviewedByName
                             FROM ApprovalRequests ar
                             LEFT JOIN Users u2 ON ar.ReviewedById = u2.Id
                             WHERE ar.RequestedById = @UserId
                             ORDER BY ar.CreatedAt DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<ApprovalRequest>(sql, new { UserId = userId });
    }

    public async Task<IEnumerable<ApprovalRequest>> GetProfileEditsByUserIdAsync(int userId)
    {
        const string sql = @"SELECT TOP 5 ar.*,
                             u1.FirstName + ' ' + u1.LastName AS RequestedByName,
                             u2.FirstName + ' ' + u2.LastName AS ReviewedByName
                             FROM ApprovalRequests ar
                             LEFT JOIN Users u1 ON ar.RequestedById = u1.Id
                             LEFT JOIN Users u2 ON ar.ReviewedById = u2.Id
                             WHERE ar.TargetEntityId = @UserId AND ar.ApprovalType = @Type
                             ORDER BY ar.CreatedAt DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<ApprovalRequest>(sql, new { UserId = userId, Type = (int)ApprovalType.ProfileEdit });
    }

    public async Task<IEnumerable<ApprovalRequest>> GetDepartmentEditsAsync(int departmentId)
    {
        const string sql = @"SELECT TOP 10 ar.*,
                             u1.FirstName + ' ' + u1.LastName AS RequestedByName,
                             u2.FirstName + ' ' + u2.LastName AS ReviewedByName
                             FROM ApprovalRequests ar
                             LEFT JOIN Users u1 ON ar.RequestedById = u1.Id
                             LEFT JOIN Users u2 ON ar.ReviewedById = u2.Id
                             WHERE ar.TargetEntityId = @DeptId AND ar.ApprovalType = @Type
                             ORDER BY ar.CreatedAt DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<ApprovalRequest>(sql, new { DeptId = departmentId, Type = (int)ApprovalType.DepartmentEdit });
    }

    public async Task<int> CreateAsync(ApprovalRequest request)
    {
        const string sql = @"INSERT INTO ApprovalRequests (ApprovalType, RequestedById, TargetEntityId, DataJson, Status, CreatedAt)
                             VALUES (@ApprovalType, @RequestedById, @TargetEntityId, @DataJson, @Status, @CreatedAt);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleAsync<int>(sql, request);
    }

    public async Task UpdateStatusAsync(int id, ApprovalStatus status, int reviewedById, string? remarks)
    {
        const string sql = @"UPDATE ApprovalRequests SET Status = @Status, ReviewedById = @ReviewedById, 
                             ReviewRemarks = @Remarks, ReviewedAt = GETUTCDATE() WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = id, Status = (int)status, ReviewedById = reviewedById, Remarks = remarks });
    }

    public async Task<int> GetPendingCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM ApprovalRequests WHERE Status = @Status";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, new { Status = (int)ApprovalStatus.Pending });
    }
}
