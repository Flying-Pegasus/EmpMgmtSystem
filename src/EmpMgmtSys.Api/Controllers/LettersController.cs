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
public class LettersController : ControllerBase
{
    private readonly ILetterRepository _letterRepo;
    private readonly IUserRepository _userRepo;

    public LettersController(ILetterRepository letterRepo, IUserRepository userRepo)
    {
        _letterRepo = letterRepo;
        _userRepo = userRepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Letter>>> GetMyLetters()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return Ok(await _letterRepo.GetByUserIdAsync(userId));
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult<IEnumerable<Letter>>> GetAll()
    {
        return Ok(await _letterRepo.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Letter>> GetById(int id)
    {
        var letter = await _letterRepo.GetByIdAsync(id);
        if (letter == null) return NotFound();
        return Ok(letter);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,CEO")]
    public async Task<ActionResult> Create([FromBody] CreateLetterDto dto)
    {
        var issuerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var callerRole = User.FindFirst(ClaimTypes.Role)?.Value;
        var ids = new List<int>();

        foreach (var recipientId in dto.IssuedToUserIds)
        {
            // Admin can only issue to employees/managers, not admins/CEO
            if (callerRole == "Admin")
            {
                var recipient = await _userRepo.GetByIdAsync(recipientId);
                if (recipient != null && (recipient.Role == UserRole.Admin || recipient.Role == UserRole.CEO))
                    continue; // skip admin/CEO recipients for admin issuers
            }

            var letter = new Letter
            {
                IssuedToUserId = recipientId,
                IssuedByUserId = issuerId,
                LetterType = dto.LetterType,
                Subject = dto.Subject,
                Body = dto.Body,
                IssuedDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            var id = await _letterRepo.CreateAsync(letter);
            ids.Add(id);
        }

        return Ok(new { message = $"Letter issued to {ids.Count} recipient(s)", ids });
    }
}
