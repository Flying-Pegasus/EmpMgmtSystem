using System.Security.Claims;
using EmpMgmtSys.Core.DTOs;
using EmpMgmtSys.Core.Interfaces;
using EmpMgmtSys.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmpMgmtSys.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IAttendanceRepository _attendanceRepo;

    public AttendanceController(IAttendanceRepository attendanceRepo)
    {
        _attendanceRepo = attendanceRepo;
    }

    [HttpGet("today")]
    public async Task<ActionResult<Attendance?>> GetToday()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return Ok(await _attendanceRepo.GetTodayAsync(userId));
    }

    [HttpPost("clock-in")]
    public async Task<ActionResult> ClockIn()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var existing = await _attendanceRepo.GetTodayAsync(userId);
        if (existing != null)
            return BadRequest(new { message = "Already clocked in today" });

        var id = await _attendanceRepo.ClockInAsync(userId);
        return Ok(new { message = "Clocked in successfully", id });
    }

    [HttpPost("clock-out")]
    public async Task<ActionResult> ClockOut()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var today = await _attendanceRepo.GetTodayAsync(userId);
        if (today == null)
            return BadRequest(new { message = "You haven't clocked in today" });
        if (today.ClockOut != null)
            return BadRequest(new { message = "Already clocked out today" });

        await _attendanceRepo.ClockOutAsync(today.Id);
        return Ok(new { message = "Clocked out successfully" });
    }

    [HttpGet("history")]
    public async Task<ActionResult<IEnumerable<Attendance>>> GetHistory(
        [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var fromDate = from ?? DateTime.UtcNow.AddDays(-30);
        var toDate = to ?? DateTime.UtcNow;
        return Ok(await _attendanceRepo.GetByUserAsync(userId, fromDate, toDate));
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult<IEnumerable<Attendance>>> GetAllByDate([FromQuery] DateTime? date)
    {
        var targetDate = date ?? DateTime.UtcNow;
        return Ok(await _attendanceRepo.GetAllByDateAsync(targetDate));
    }

    [HttpGet("monthly")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult<IEnumerable<AttendanceReportDto>>> GetMonthlyReport(
        [FromQuery] int? year, [FromQuery] int? month)
    {
        var y = year ?? DateTime.UtcNow.Year;
        var m = month ?? DateTime.UtcNow.Month;
        var records = await _attendanceRepo.GetAllByMonthAsync(y, m);

        var report = records
            .GroupBy(r => r.UserId)
            .Select(g => new AttendanceReportDto
            {
                UserId = g.Key,
                EmployeeName = g.First().EmployeeName ?? "Unknown",
                TotalDaysWorked = g.Select(r => r.Date.Date).Distinct().Count(),
                TotalHoursWorked = g.Where(r => r.HoursWorked.HasValue).Sum(r => r.HoursWorked!.Value),
                AvgHoursPerDay = g.Where(r => r.HoursWorked.HasValue && r.HoursWorked > 0).Any()
                    ? g.Where(r => r.HoursWorked.HasValue && r.HoursWorked > 0).Average(r => r.HoursWorked!.Value)
                    : 0,
                LateArrivals = g.Count(r => r.ClockIn.HasValue && r.ClockIn.Value.TimeOfDay > TimeSpan.FromHours(9.5))
            })
            .OrderBy(r => r.EmployeeName)
            .ToList();

        return Ok(report);
    }

    [HttpGet("employee/{userId}")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult<IEnumerable<Attendance>>> GetEmployeeMonthlyReport(
        int userId, [FromQuery] int? year, [FromQuery] int? month)
    {
        var y = year ?? DateTime.UtcNow.Year;
        var m = month ?? DateTime.UtcNow.Month;
        var start = new DateTime(y, m, 1);
        var end = start.AddMonths(1).AddTicks(-1);
        
        var records = await _attendanceRepo.GetByUserAsync(userId, start, end);
        return Ok(records);
    }
}
