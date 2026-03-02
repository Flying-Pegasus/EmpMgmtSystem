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

    public DepartmentsController(IDepartmentRepository deptRepo)
    {
        _deptRepo = deptRepo;
    }

    [HttpGet]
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
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Create([FromBody] Department department)
    {
        department.CreatedAt = DateTime.UtcNow;
        var id = await _deptRepo.CreateAsync(department);
        return Ok(new { message = "Department created", id });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Update(int id, [FromBody] Department department)
    {
        department.Id = id;
        await _deptRepo.UpdateAsync(department);
        return Ok(new { message = "Department updated" });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(int id)
    {
        await _deptRepo.DeleteAsync(id);
        return Ok(new { message = "Department deleted" });
    }
}
