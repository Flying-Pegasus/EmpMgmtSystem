using Dapper;
using EmpMgmtSys.Core.Interfaces;
using EmpMgmtSys.Core.Models;
using EmpMgmtSys.Infrastructure.Data;

namespace EmpMgmtSys.Infrastructure.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly DapperContext _context;

    public MessageRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<Message?> GetByIdAsync(int id)
    {
        const string sql = @"SELECT m.*, 
                             s.FirstName + ' ' + s.LastName AS SenderName, s.Email AS SenderEmail,
                             r.FirstName + ' ' + r.LastName AS ReceiverName, r.Email AS ReceiverEmail
                             FROM Messages m
                             JOIN Users s ON m.SenderId = s.Id
                             JOIN Users r ON m.ReceiverId = r.Id
                             WHERE m.Id = @Id";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Message>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Message>> GetInboxAsync(int userId)
    {
        const string sql = @"SELECT m.*, 
                             s.FirstName + ' ' + s.LastName AS SenderName, s.Email AS SenderEmail
                             FROM Messages m
                             JOIN Users s ON m.SenderId = s.Id
                             WHERE m.ReceiverId = @UserId AND m.IsDeletedByReceiver = 0
                             ORDER BY m.CreatedAt DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Message>(sql, new { UserId = userId });
    }

    public async Task<IEnumerable<Message>> GetSentAsync(int userId)
    {
        const string sql = @"SELECT m.*, 
                             r.FirstName + ' ' + r.LastName AS ReceiverName, r.Email AS ReceiverEmail
                             FROM Messages m
                             JOIN Users r ON m.ReceiverId = r.Id
                             WHERE m.SenderId = @UserId AND m.IsDeletedBySender = 0
                             ORDER BY m.CreatedAt DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Message>(sql, new { UserId = userId });
    }

    public async Task<IEnumerable<Message>> GetThreadAsync(int parentMessageId)
    {
        const string sql = @"SELECT m.*, 
                             s.FirstName + ' ' + s.LastName AS SenderName, s.Email AS SenderEmail,
                             r.FirstName + ' ' + r.LastName AS ReceiverName, r.Email AS ReceiverEmail
                             FROM Messages m
                             JOIN Users s ON m.SenderId = s.Id
                             JOIN Users r ON m.ReceiverId = r.Id
                             WHERE m.ParentMessageId = @ParentId OR m.Id = @ParentId
                             ORDER BY m.CreatedAt";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Message>(sql, new { ParentId = parentMessageId });
    }

    public async Task<int> CreateAsync(Message message)
    {
        const string sql = @"INSERT INTO Messages (SenderId, ReceiverId, ParentMessageId, Subject, Body, IsRead, IsStarred, IsDeletedBySender, IsDeletedByReceiver, CreatedAt)
                             VALUES (@SenderId, @ReceiverId, @ParentMessageId, @Subject, @Body, 0, 0, 0, 0, @CreatedAt);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleAsync<int>(sql, message);
    }

    public async Task MarkAsReadAsync(int id)
    {
        const string sql = "UPDATE Messages SET IsRead = 1 WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = id });
    }

    public async Task ToggleStarAsync(int id)
    {
        const string sql = "UPDATE Messages SET IsStarred = CASE WHEN IsStarred = 1 THEN 0 ELSE 1 END WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = id });
    }

    public async Task DeleteForReceiverAsync(int id)
    {
        const string sql = "UPDATE Messages SET IsDeletedByReceiver = 1 WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = id });
    }

    public async Task DeleteForSenderAsync(int id)
    {
        const string sql = "UPDATE Messages SET IsDeletedBySender = 1 WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<int> GetUnreadCountAsync(int userId)
    {
        const string sql = "SELECT COUNT(*) FROM Messages WHERE ReceiverId = @UserId AND IsRead = 0 AND IsDeletedByReceiver = 0";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, new { UserId = userId });
    }
}
