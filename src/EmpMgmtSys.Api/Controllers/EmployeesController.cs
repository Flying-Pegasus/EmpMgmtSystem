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
public class EmployeesController : ControllerBase
{
    private readonly IUserRepository _userRepo;

    public EmployeesController(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetAll()
    {
        var users = await _userRepo.GetAllAsync();
        // Strip password hashes before returning
        foreach (var u in users) u.PasswordHash = string.Empty;
        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetById(int id)
    {
        var user = await _userRepo.GetByIdAsync(id);
        if (user == null) return NotFound();
        user.PasswordHash = string.Empty;
        return Ok(user);
    }

    [HttpGet("department/{departmentId}")]
    public async Task<ActionResult<IEnumerable<User>>> GetByDepartment(int departmentId)
    {
        var users = await _userRepo.GetByDepartmentAsync(departmentId);
        foreach (var u in users) u.PasswordHash = string.Empty;
        return Ok(users);
    }

    [HttpGet("pending-approvals")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<User>>> GetPendingApprovals()
    {
        var users = await _userRepo.GetPendingApprovalsAsync();
        foreach (var u in users) u.PasswordHash = string.Empty;
        return Ok(users);
    }

    [HttpPut("{id}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Approve(int id)
    {
        await _userRepo.UpdateStatusAsync(id, AccountStatus.Active);
        return Ok(new { message = "Employee approved" });
    }

    [HttpPut("{id}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Reject(int id)
    {
        await _userRepo.UpdateStatusAsync(id, AccountStatus.Inactive);
        return Ok(new { message = "Employee rejected" });
    }

    [HttpPut("{id}/suspend")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Suspend(int id)
    {
        await _userRepo.UpdateStatusAsync(id, AccountStatus.Suspended);
        return Ok(new { message = "Employee suspended" });
    }

    [HttpPut("profile")]
    public async Task<ActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var user = await _userRepo.GetByIdAsync(userId);
        if (user == null) return NotFound();

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.Phone = dto.Phone;
        user.JobTitle = dto.JobTitle;
        user.DepartmentId = dto.DepartmentId;
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepo.UpdateAsync(user);
        return Ok(new { message = "Profile updated" });
    }

    [HttpGet("profile")]
    public async Task<ActionResult<User>> GetProfile()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var user = await _userRepo.GetByIdAsync(userId);
        if (user == null) return NotFound();
        user.PasswordHash = string.Empty;
        return Ok(user);
    }
}
