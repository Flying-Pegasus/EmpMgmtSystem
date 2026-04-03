using System.Security.Claims;
using System.Text.Json;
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
public class ApprovalsController : ControllerBase
{
    private readonly IApprovalRepository _approvalRepo;
    private readonly IDepartmentRepository _deptRepo;
    private readonly IUserRepository _userRepo;

    public ApprovalsController(
        IApprovalRepository approvalRepo,
        IDepartmentRepository deptRepo,
        IUserRepository userRepo)
    {
        _approvalRepo = approvalRepo;
        _deptRepo = deptRepo;
        _userRepo = userRepo;
    }

    [HttpGet("pending")]
    [Authorize(Roles = "CEO,Admin")]
    public async Task<ActionResult<IEnumerable<ApprovalRequest>>> GetPending()
    {
        return Ok(await _approvalRepo.GetPendingAsync());
    }

    [HttpGet("all")]
    [Authorize(Roles = "CEO,Admin")]
    public async Task<ActionResult<IEnumerable<ApprovalRequest>>> GetAll()
    {
        return Ok(await _approvalRepo.GetAllAsync());
    }

    [HttpGet("profile-history")]
    public async Task<ActionResult<IEnumerable<ApprovalRequest>>> GetMyProfileHistory()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return Ok(await _approvalRepo.GetProfileEditsByUserIdAsync(userId));
    }

    [HttpGet("department-history/{id}")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult<IEnumerable<ApprovalRequest>>> GetDepartmentHistory(int id)
    {
        return Ok(await _approvalRepo.GetDepartmentEditsAsync(id));
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "CEO,Admin")]
    public async Task<ActionResult<ApprovalRequest>> GetById(int id)
    {
        var req = await _approvalRepo.GetByIdAsync(id);
        if (req == null) return NotFound();
        return Ok(req);
    }

    [HttpPut("{id}/action")]
    [Authorize(Roles = "CEO")]
    public async Task<ActionResult> TakeAction(int id, [FromBody] ApprovalActionDto dto)
    {
        var ceoId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var request = await _approvalRepo.GetByIdAsync(id);
        if (request == null) return NotFound();

        await _approvalRepo.UpdateStatusAsync(id, dto.Status, ceoId, dto.Remarks);

        // If approved, apply the change
        if (dto.Status == ApprovalStatus.Approved)
        {
            switch (request.ApprovalType)
            {
                case ApprovalType.DepartmentEdit:
                    if (request.TargetEntityId.HasValue)
                    {
                        var deptData = JsonSerializer.Deserialize<DepartmentEditData>(request.DataJson);
                        if (deptData != null)
                        {
                            var dept = await _deptRepo.GetByIdAsync(request.TargetEntityId.Value);
                            if (dept != null)
                            {
                                dept.Name = deptData.Name ?? dept.Name;
                                dept.Description = deptData.Description ?? dept.Description;
                                await _deptRepo.UpdateAsync(dept);
                            }
                        }
                    }
                    break;

                case ApprovalType.ProfileEdit:
                    if (request.TargetEntityId.HasValue)
                    {
                        var profileChanges = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(request.DataJson);
                        if (profileChanges != null)
                        {
                            var user = await _userRepo.GetByIdAsync(request.TargetEntityId.Value);
                            if (user != null)
                            {
                                if (profileChanges.ContainsKey("FirstName")) user.FirstName = profileChanges["FirstName"].GetString() ?? user.FirstName;
                                if (profileChanges.ContainsKey("LastName")) user.LastName = profileChanges["LastName"].GetString() ?? user.LastName;
                                if (profileChanges.ContainsKey("Phone")) user.Phone = profileChanges["Phone"].GetString() ?? user.Phone;
                                if (profileChanges.ContainsKey("JobTitle")) user.JobTitle = profileChanges["JobTitle"].ValueKind == JsonValueKind.Null ? null : profileChanges["JobTitle"].GetString();
                                if (profileChanges.ContainsKey("DepartmentId")) user.DepartmentId = profileChanges["DepartmentId"].ValueKind == JsonValueKind.Null ? null : profileChanges["DepartmentId"].GetInt32();

                                user.UpdatedAt = DateTime.UtcNow;
                                await _userRepo.UpdateAsync(user);
                            }
                        }
                    }
                    break;
            }
        }

        return Ok(new { message = $"Request {dto.Status}" });
    }

    [HttpGet("count")]
    [Authorize(Roles = "CEO,Admin")]
    public async Task<ActionResult<int>> GetPendingCount()
    {
        return Ok(await _approvalRepo.GetPendingCountAsync());
    }

    // Helper DTO for deserialization
    private class DepartmentEditData
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
    }
}
