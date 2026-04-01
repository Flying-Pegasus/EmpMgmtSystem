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
    private readonly IApprovalRepository _approvalRepo;

    public EmployeesController(IUserRepository userRepo, IApprovalRepository approvalRepo)
    {
        _userRepo = userRepo;
        _approvalRepo = approvalRepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetAll()
    {
        var users = await _userRepo.GetAllAsync();
        var callerRole = User.FindFirst(ClaimTypes.Role)?.Value;
        foreach (var u in users)
        {
            u.PasswordHash = string.Empty;
            // Only CEO can see salary
            if (callerRole != "CEO") u.Salary = 0;
        }
        return Ok(users);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetById(int id)
    {
        var user = await _userRepo.GetByIdAsync(id);
        if (user == null) return NotFound();
        user.PasswordHash = string.Empty;
        var callerRole = User.FindFirst(ClaimTypes.Role)?.Value;
        if (callerRole != "CEO") user.Salary = 0;
        return Ok(user);
    }

    [HttpGet("department/{departmentId}")]
    public async Task<ActionResult<IEnumerable<User>>> GetByDepartment(int departmentId)
    {
        var users = await _userRepo.GetByDepartmentAsync(departmentId);
        foreach (var u in users) u.PasswordHash = string.Empty;
        return Ok(users);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<UserSearchDto>>> SearchUsers([FromQuery] string? q)
    {
        var users = await _userRepo.SearchUsersAsync(q);
        var results = users.Select(u => new UserSearchDto
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email,
            Role = u.Role.ToString()
        });
        return Ok(results);
    }

    [HttpGet("pending-approvals")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult<IEnumerable<User>>> GetPendingApprovals()
    {
        var users = await _userRepo.GetPendingApprovalsAsync();
        foreach (var u in users) u.PasswordHash = string.Empty;
        return Ok(users);
    }

    [HttpPut("{id}/approve")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult> Approve(int id)
    {
        await _userRepo.UpdateStatusAsync(id, AccountStatus.Active);
        return Ok(new { message = "Employee approved" });
    }

    [HttpPut("{id}/reject")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult> Reject(int id)
    {
        await _userRepo.UpdateStatusAsync(id, AccountStatus.Inactive);
        return Ok(new { message = "Employee rejected" });
    }

    [HttpPut("{id}/suspend")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult> Suspend(int id)
    {
        await _userRepo.UpdateStatusAsync(id, AccountStatus.Suspended);
        return Ok(new { message = "Employee suspended" });
    }

    [HttpPut("{id}/role")]
    [Authorize(Roles = "CEO")]
    public async Task<ActionResult> UpdateRole(int id, [FromBody] UpdateRoleDto dto)
    {
        await _userRepo.UpdateRoleAsync(id, dto.Role);
        return Ok(new { message = $"Role updated to {dto.Role}" });
    }

    [HttpPut("{id}/salary")]
    [Authorize(Roles = "CEO")]
    public async Task<ActionResult> UpdateSalary(int id, [FromBody] UpdateSalaryDto dto)
    {
        await _userRepo.UpdateSalaryAsync(id, dto.Salary);
        return Ok(new { message = "Salary updated" });
    }

    [HttpPut("profile")]
    public async Task<ActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
        var user = await _userRepo.GetByIdAsync(userId);
        if (user == null) return NotFound();

        // Only CEO can edit directly; others need approval
        if (userRole != "CEO")
        {
            var changes = new Dictionary<string, object?>();
            if (user.FirstName != dto.FirstName) changes["FirstName"] = dto.FirstName;
            if (user.LastName != dto.LastName) changes["LastName"] = dto.LastName;
            if (user.Phone != dto.Phone) changes["Phone"] = dto.Phone;
            if (user.JobTitle != dto.JobTitle) changes["JobTitle"] = dto.JobTitle;
            if (user.DepartmentId != dto.DepartmentId) changes["DepartmentId"] = dto.DepartmentId;

            if (!changes.Any()) return BadRequest(new { message = "No changes detected" });

            var approvalRequest = new ApprovalRequest
            {
                ApprovalType = ApprovalType.ProfileEdit,
                RequestedById = userId,
                TargetEntityId = userId,
                DataJson = System.Text.Json.JsonSerializer.Serialize(changes),
                Status = ApprovalStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };
            await _approvalRepo.CreateAsync(approvalRequest);
            return Ok(new { message = "Profile update submitted for approval" });
        }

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
