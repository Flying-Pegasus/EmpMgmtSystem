namespace EmpMgmtSys.Core.Models;

public class Attendance
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime Date { get; set; }
    public DateTime? ClockIn { get; set; }
    public DateTime? ClockOut { get; set; }
    public string? Notes { get; set; }

    // Navigation helpers
    public string? EmployeeName { get; set; }
    public double? HoursWorked => ClockIn.HasValue && ClockOut.HasValue
        ? (ClockOut.Value - ClockIn.Value).TotalHours
        : null;
}
