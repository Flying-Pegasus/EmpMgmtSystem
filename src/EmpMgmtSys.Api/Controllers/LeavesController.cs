using System.Security.Claims;
using EmpMgmtSys.Core.DTOs;
using EmpMgmtSys.Core.Enums;
using EmpMgmtSys.Core.Interfaces;
using EmpMgmtSys.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmpMgmtSys.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LeavesController : ControllerBase
{
    private readonly ILeaveRepository _leaveRepo;
    private readonly IUserRepository _userRepo;

    public LeavesController(ILeaveRepository leaveRepo, IUserRepository userRepo)
    {
        _leaveRepo = leaveRepo;
        _userRepo = userRepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LeaveRequest>>> GetMyLeaves()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return Ok(await _leaveRepo.GetByUserIdAsync(userId));
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult<IEnumerable<LeaveRequest>>> GetAll()
    {
        return Ok(await _leaveRepo.GetAllAsync());
    }

    [HttpGet("pending")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult<IEnumerable<LeaveRequest>>> GetPending()
    {
        var callerRole = User.FindFirst(ClaimTypes.Role)?.Value;

        if (callerRole == "CEO")
        {
            // CEO sees all pending leaves
            return Ok(await _leaveRepo.GetPendingAsync());
        }

        // Admin sees only non-admin pending leaves (employee/manager leaves)
        var allPending = await _leaveRepo.GetPendingAsync();
        var filtered = new List<LeaveRequest>();
        foreach (var leave in allPending)
        {
            var applicant = await _userRepo.GetByIdAsync(leave.UserId);
            if (applicant != null && applicant.Role != UserRole.Admin && applicant.Role != UserRole.CEO)
                filtered.Add(leave);
        }
        return Ok(filtered);
    }

    [HttpGet("pending-admin")]
    [Authorize(Roles = "CEO")]
    public async Task<ActionResult<IEnumerable<LeaveRequest>>> GetPendingAdminLeaves()
    {
        // CEO-only: get pending leaves from Admin users
        var adminLeaves = await _leaveRepo.GetPendingByApplicantRoleAsync((int)UserRole.Admin);
        return Ok(adminLeaves);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LeaveRequest>> GetById(int id)
    {
        var leave = await _leaveRepo.GetByIdAsync(id);
        if (leave == null) return NotFound();
        return Ok(leave);
    }

    [HttpPost]
    public async Task<ActionResult> Apply([FromBody] LeaveRequestDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var leave = new LeaveRequest
        {
            UserId = userId,
            LeaveType = dto.LeaveType,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Reason = dto.Reason,
            Status = LeaveStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var id = await _leaveRepo.CreateAsync(leave);
        return Ok(new { message = "Leave request submitted", id });
    }

    [HttpPut("{id}/action")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult> TakeAction(int id, [FromBody] LeaveActionDto dto)
    {
        var callerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var callerRole = User.FindFirst(ClaimTypes.Role)?.Value;

        var leave = await _leaveRepo.GetByIdAsync(id);
        if (leave == null) return NotFound();

        // Check: Admin leaves can only be acted on by CEO
        var applicant = await _userRepo.GetByIdAsync(leave.UserId);
        if (applicant?.Role == UserRole.Admin && callerRole != "CEO")
            return Forbid();

        await _leaveRepo.UpdateStatusAsync(id, dto.Status, callerId, dto.AdminRemarks);
        return Ok(new { message = $"Leave request {dto.Status}" });
    }

    [HttpGet("balance")]
    public async Task<ActionResult<LeaveBalance>> GetBalance()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var balance = await _leaveRepo.GetBalanceAsync(userId, DateTime.UtcNow.Year);

        if (balance == null)
        {
            balance = new LeaveBalance
            {
                UserId = userId,
                Year = DateTime.UtcNow.Year,
                CasualLeaves = 12,
                SickLeaves = 12,
                EarnedLeaves = 15
            };
            await _leaveRepo.CreateBalanceAsync(balance);
        }

        return Ok(balance);
    }
}
