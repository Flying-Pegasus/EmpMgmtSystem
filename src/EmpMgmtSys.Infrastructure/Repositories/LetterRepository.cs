using Dapper;
using EmpMgmtSys.Core.Interfaces;
using EmpMgmtSys.Core.Models;
using EmpMgmtSys.Infrastructure.Data;

namespace EmpMgmtSys.Infrastructure.Repositories;

public class LetterRepository : ILetterRepository
{
    private readonly DapperContext _context;

    public LetterRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<Letter?> GetByIdAsync(int id)
    {
        const string sql = @"SELECT l.*, 
                             u1.FirstName + ' ' + u1.LastName AS IssuedToName,
                             u2.FirstName + ' ' + u2.LastName AS IssuedByName
                             FROM Letters l
                             JOIN Users u1 ON l.IssuedToUserId = u1.Id
                             JOIN Users u2 ON l.IssuedByUserId = u2.Id
                             WHERE l.Id = @Id";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Letter>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Letter>> GetByUserIdAsync(int userId)
    {
        const string sql = @"SELECT l.*, 
                             u2.FirstName + ' ' + u2.LastName AS IssuedByName
                             FROM Letters l
                             JOIN Users u2 ON l.IssuedByUserId = u2.Id
                             WHERE l.IssuedToUserId = @UserId
                             ORDER BY l.CreatedAt DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Letter>(sql, new { UserId = userId });
    }

    public async Task<IEnumerable<Letter>> GetAllAsync()
    {
        const string sql = @"SELECT l.*, 
                             u1.FirstName + ' ' + u1.LastName AS IssuedToName,
                             u2.FirstName + ' ' + u2.LastName AS IssuedByName
                             FROM Letters l
                             JOIN Users u1 ON l.IssuedToUserId = u1.Id
                             JOIN Users u2 ON l.IssuedByUserId = u2.Id
                             ORDER BY l.CreatedAt DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Letter>(sql);
    }

    public async Task<int> CreateAsync(Letter letter)
    {
        const string sql = @"INSERT INTO Letters (IssuedToUserId, IssuedByUserId, LetterType, Subject, Body, IssuedDate, CreatedAt)
                             VALUES (@IssuedToUserId, @IssuedByUserId, @LetterType, @Subject, @Body, @IssuedDate, @CreatedAt);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleAsync<int>(sql, letter);
    }
}
