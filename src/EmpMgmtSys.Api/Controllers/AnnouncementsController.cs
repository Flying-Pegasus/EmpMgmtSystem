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
public class AnnouncementsController : ControllerBase
{
    private readonly IAnnouncementRepository _announcementRepo;

    public AnnouncementsController(IAnnouncementRepository announcementRepo)
    {
        _announcementRepo = announcementRepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Announcement>>> GetAll()
    {
        return Ok(await _announcementRepo.GetAllActiveAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Announcement>> GetById(int id)
    {
        var announcement = await _announcementRepo.GetByIdAsync(id);
        if (announcement == null) return NotFound();
        return Ok(announcement);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult> Create([FromBody] CreateAnnouncementDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var announcement = new Announcement
        {
            Title = dto.Title,
            Content = dto.Content,
            PostedById = userId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var id = await _announcementRepo.CreateAsync(announcement);
        return Ok(new { message = "Announcement posted", id });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult> Update(int id, [FromBody] CreateAnnouncementDto dto)
    {
        var announcement = await _announcementRepo.GetByIdAsync(id);
        if (announcement == null) return NotFound();

        announcement.Title = dto.Title;
        announcement.Content = dto.Content;
        await _announcementRepo.UpdateAsync(announcement);

        return Ok(new { message = "Announcement updated" });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult> Delete(int id)
    {
        await _announcementRepo.DeactivateAsync(id);
        return Ok(new { message = "Announcement removed" });
    }
}
