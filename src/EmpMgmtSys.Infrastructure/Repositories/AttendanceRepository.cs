using Dapper;
using EmpMgmtSys.Core.Interfaces;
using EmpMgmtSys.Core.Models;
using EmpMgmtSys.Infrastructure.Data;

namespace EmpMgmtSys.Infrastructure.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly DapperContext _context;

    public AttendanceRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<Attendance?> GetTodayAsync(int userId)
    {
        const string sql = @"SELECT * FROM Attendance 
                             WHERE UserId = @UserId AND CAST(Date AS DATE) = CAST(GETUTCDATE() AS DATE)";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Attendance>(sql, new { UserId = userId });
    }

    public async Task<IEnumerable<Attendance>> GetByUserAsync(int userId, DateTime from, DateTime to)
    {
        const string sql = @"SELECT a.*, u.FirstName + ' ' + u.LastName AS EmployeeName
                             FROM Attendance a
                             JOIN Users u ON a.UserId = u.Id
                             WHERE a.UserId = @UserId AND a.Date BETWEEN @From AND @To
                             ORDER BY a.Date DESC";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Attendance>(sql, new { UserId = userId, From = from, To = to });
    }

    public async Task<IEnumerable<Attendance>> GetAllByDateAsync(DateTime date)
    {
        const string sql = @"SELECT a.*, u.FirstName + ' ' + u.LastName AS EmployeeName
                             FROM Attendance a
                             JOIN Users u ON a.UserId = u.Id
                             WHERE CAST(a.Date AS DATE) = CAST(@Date AS DATE)
                             ORDER BY a.ClockIn";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Attendance>(sql, new { Date = date });
    }

    public async Task<int> ClockInAsync(int userId)
    {
        const string sql = @"INSERT INTO Attendance (UserId, Date, ClockIn) 
                             VALUES (@UserId, GETUTCDATE(), GETUTCDATE());
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleAsync<int>(sql, new { UserId = userId });
    }

    public async Task ClockOutAsync(int id)
    {
        const string sql = "UPDATE Attendance SET ClockOut = GETUTCDATE() WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<IEnumerable<Attendance>> GetAllByMonthAsync(int year, int month)
    {
        const string sql = @"SELECT a.*, u.FirstName + ' ' + u.LastName AS EmployeeName,
                             d.Name AS DepartmentName
                             FROM Attendance a
                             JOIN Users u ON a.UserId = u.Id
                             LEFT JOIN Departments d ON u.DepartmentId = d.Id
                             WHERE YEAR(a.Date) = @Year AND MONTH(a.Date) = @Month
                             ORDER BY u.FirstName, a.Date";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Attendance>(sql, new { Year = year, Month = month });
    }

    public async Task<int> GetTodayPresentCountAsync()
    {
        const string sql = "SELECT COUNT(DISTINCT UserId) FROM Attendance WHERE CAST(Date AS DATE) = CAST(GETUTCDATE() AS DATE)";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }
}
