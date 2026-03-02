using Dapper;
using EmpMgmtSys.Core.Interfaces;
using EmpMgmtSys.Core.Models;
using EmpMgmtSys.Infrastructure.Data;

namespace EmpMgmtSys.Infrastructure.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly DapperContext _context;

    public DepartmentRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<Department?> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM Departments WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Department>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
    {
        const string sql = "SELECT * FROM Departments ORDER BY Name";
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Department>(sql);
    }

    public async Task<int> CreateAsync(Department department)
    {
        const string sql = @"INSERT INTO Departments (Name, Description, CreatedAt) 
                             VALUES (@Name, @Description, @CreatedAt);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";
        using var connection = _context.CreateConnection();
        return await connection.QuerySingleAsync<int>(sql, department);
    }

    public async Task UpdateAsync(Department department)
    {
        const string sql = "UPDATE Departments SET Name = @Name, Description = @Description WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, department);
    }

    public async Task DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Departments WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<int> GetTotalCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM Departments";
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }
}
