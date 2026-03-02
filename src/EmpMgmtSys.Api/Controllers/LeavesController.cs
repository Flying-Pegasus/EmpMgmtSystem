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

    public LeavesController(ILeaveRepository leaveRepo)
    {
        _leaveRepo = leaveRepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<LeaveRequest>>> GetMyLeaves()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return Ok(await _leaveRepo.GetByUserIdAsync(userId));
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<LeaveRequest>>> GetAll()
    {
        return Ok(await _leaveRepo.GetAllAsync());
    }

    [HttpGet("pending")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<LeaveRequest>>> GetPending()
    {
        return Ok(await _leaveRepo.GetPendingAsync());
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
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> TakeAction(int id, [FromBody] LeaveActionDto dto)
    {
        var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        await _leaveRepo.UpdateStatusAsync(id, dto.Status, adminId, dto.AdminRemarks);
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
