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
public class LettersController : ControllerBase
{
    private readonly ILetterRepository _letterRepo;

    public LettersController(ILetterRepository letterRepo)
    {
        _letterRepo = letterRepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Letter>>> GetMyLetters()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return Ok(await _letterRepo.GetByUserIdAsync(userId));
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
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
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Create([FromBody] CreateLetterDto dto)
    {
        var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var letter = new Letter
        {
            IssuedToUserId = dto.IssuedToUserId,
            IssuedByUserId = adminId,
            LetterType = dto.LetterType,
            Subject = dto.Subject,
            Body = dto.Body,
            IssuedDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        var id = await _letterRepo.CreateAsync(letter);
        return Ok(new { message = "Letter issued", id });
    }
}
