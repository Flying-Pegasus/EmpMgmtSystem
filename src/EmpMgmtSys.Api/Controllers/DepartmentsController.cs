using System.Security.Claims;
using EmpMgmtSys.Core.Enums;
using EmpMgmtSys.Core.Interfaces;
using EmpMgmtSys.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmpMgmtSys.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentRepository _deptRepo;
    private readonly IApprovalRepository _approvalRepo;

    public DepartmentsController(IDepartmentRepository deptRepo, IApprovalRepository approvalRepo)
    {
        _deptRepo = deptRepo;
        _approvalRepo = approvalRepo;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<Department>>> GetAll()
    {
        return Ok(await _deptRepo.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Department>> GetById(int id)
    {
        var dept = await _deptRepo.GetByIdAsync(id);
        if (dept == null) return NotFound();
        return Ok(dept);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult> Create([FromBody] Department department)
    {
        department.CreatedAt = DateTime.UtcNow;
        var id = await _deptRepo.CreateAsync(department);
        return Ok(new { message = "Department created", id });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult> Update(int id, [FromBody] Department department)
    {
        var callerRole = User.FindFirst(ClaimTypes.Role)?.Value;
        var callerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        // Admin edits need CEO approval; CEO edits directly
        if (callerRole == "Admin")
        {
            var currentDept = await _deptRepo.GetByIdAsync(id);
            if (currentDept == null) return NotFound();

            var changes = new Dictionary<string, object?>();
            if (currentDept.Name != department.Name) changes["Name"] = department.Name;
            if (currentDept.Description != department.Description) changes["Description"] = department.Description;

            if (!changes.Any()) return BadRequest(new { message = "No changes detected" });

            var dataJson = System.Text.Json.JsonSerializer.Serialize(changes);
            var approvalRequest = new ApprovalRequest
            {
                ApprovalType = ApprovalType.DepartmentEdit,
                RequestedById = callerId,
                TargetEntityId = id,
                DataJson = dataJson,
                Status = ApprovalStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };
            await _approvalRepo.CreateAsync(approvalRequest);
            return Ok(new { message = "Department edit submitted for CEO approval" });
        }

        department.Id = id;
        await _deptRepo.UpdateAsync(department);
        return Ok(new { message = "Department updated" });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult> Delete(int id)
    {
        await _deptRepo.DeleteAsync(id);
        return Ok(new { message = "Department deleted" });
    }
}
