using EmpMgmtSys.Core.Models;

namespace EmpMgmtSys.Core.Interfaces;

public interface IAttendanceRepository
{
    Task<Attendance?> GetTodayAsync(int userId);
    Task<IEnumerable<Attendance>> GetByUserAsync(int userId, DateTime from, DateTime to);
    Task<IEnumerable<Attendance>> GetAllByDateAsync(DateTime date);
    Task<IEnumerable<Attendance>> GetAllByMonthAsync(int year, int month);
    Task<int> ClockInAsync(int userId);
    Task ClockOutAsync(int id);
    Task<int> GetTodayPresentCountAsync();
}
