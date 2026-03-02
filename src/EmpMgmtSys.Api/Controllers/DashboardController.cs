using System.Security.Claims;
using EmpMgmtSys.Core.DTOs;
using EmpMgmtSys.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmpMgmtSys.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IUserRepository _userRepo;
    private readonly IDepartmentRepository _deptRepo;
    private readonly ILeaveRepository _leaveRepo;
    private readonly IAttendanceRepository _attendanceRepo;
    private readonly IMessageRepository _messageRepo;

    public DashboardController(
        IUserRepository userRepo,
        IDepartmentRepository deptRepo,
        ILeaveRepository leaveRepo,
        IAttendanceRepository attendanceRepo,
        IMessageRepository messageRepo)
    {
        _userRepo = userRepo;
        _deptRepo = deptRepo;
        _leaveRepo = leaveRepo;
        _attendanceRepo = attendanceRepo;
        _messageRepo = messageRepo;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardDto>> GetDashboard()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var dashboard = new DashboardDto
        {
            TotalEmployees = await _userRepo.GetTotalCountAsync(),
            TotalDepartments = await _deptRepo.GetTotalCountAsync(),
            PendingLeaveRequests = await _leaveRepo.GetPendingCountAsync(),
            TodayPresent = await _attendanceRepo.GetTodayPresentCountAsync(),
            UnreadMessages = await _messageRepo.GetUnreadCountAsync(userId),
            PendingApprovals = (await _userRepo.GetPendingApprovalsAsync()).Count()
        };

        return Ok(dashboard);
    }
}
