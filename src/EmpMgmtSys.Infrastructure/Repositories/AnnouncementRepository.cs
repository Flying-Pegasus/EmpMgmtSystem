using Dapper;
using EmpMgmtSys.Core.Interfaces;
using EmpMgmtSys.Core.Models;
using EmpMgmtSys.Infrastructure.Data;

namespace EmpMgmtSys.Infrastructure.Repositories;

public class AnnouncementRepository : IAnnouncementRepository
{
    private readonly DapperContext _context;

    public AnnouncementRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<Announcement?> GetByIdAsync(int id)
    {
        const string sql = @"SELECT a.*, u.FirstName + ' ' + u.LastName AS PostedByName
                             FROM Announcements a
                             JOIN Users u ON a.PostedById = u.Id
                             WHERE a.Id = @Id";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Announcement>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Announcement>> GetAllActiveAsync()
    {
        const string sql = @"SELECT a.*, u.FirstName + ' ' + u.LastName AS PostedByName
                             FROM Announcements a
                             JOIN Users u ON a.PostedById = u.Id
                             WHERE a.IsActive = 1
                             ORDER BY a.CreatedAt DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Announcement>(sql);
    }

    public async Task<int> CreateAsync(Announcement announcement)
    {
        const string sql = @"INSERT INTO Announcements (Title, Content, PostedById, IsActive, CreatedAt)
                             VALUES (@Title, @Content, @PostedById, @IsActive, @CreatedAt);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleAsync<int>(sql, announcement);
    }

    public async Task UpdateAsync(Announcement announcement)
    {
        const string sql = "UPDATE Announcements SET Title = @Title, Content = @Content WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, announcement);
    }

    public async Task DeactivateAsync(int id)
    {
        const string sql = "UPDATE Announcements SET IsActive = 0 WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = id });
    }
}
