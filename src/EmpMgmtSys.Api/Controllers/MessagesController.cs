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
public class MessagesController : ControllerBase
{
    private readonly IMessageRepository _msgRepo;

    public MessagesController(IMessageRepository msgRepo)
    {
        _msgRepo = msgRepo;
    }

    [HttpGet("inbox")]
    public async Task<ActionResult<IEnumerable<Message>>> GetInbox()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return Ok(await _msgRepo.GetInboxAsync(userId));
    }

    [HttpGet("sent")]
    public async Task<ActionResult<IEnumerable<Message>>> GetSent()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return Ok(await _msgRepo.GetSentAsync(userId));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Message>> GetById(int id)
    {
        var msg = await _msgRepo.GetByIdAsync(id);
        if (msg == null) return NotFound();
        return Ok(msg);
    }

    [HttpGet("thread/{parentId}")]
    public async Task<ActionResult<IEnumerable<Message>>> GetThread(int parentId)
    {
        return Ok(await _msgRepo.GetThreadAsync(parentId));
    }

    [HttpPost]
    public async Task<ActionResult> Send([FromBody] ComposeMessageDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var ids = new List<int>();

        foreach (var receiverId in dto.ReceiverIds)
        {
            var message = new Message
            {
                SenderId = userId,
                ReceiverId = receiverId,
                ParentMessageId = dto.ParentMessageId,
                Subject = dto.Subject,
                Body = dto.Body,
                CreatedAt = DateTime.UtcNow
            };
            var id = await _msgRepo.CreateAsync(message);
            ids.Add(id);
        }

        return Ok(new { message = $"Message sent to {ids.Count} recipient(s)", ids });
    }

    [HttpPut("{id}/read")]
    public async Task<ActionResult> MarkRead(int id)
    {
        await _msgRepo.MarkAsReadAsync(id);
        return Ok(new { message = "Marked as read" });
    }

    [HttpPut("{id}/star")]
    public async Task<ActionResult> ToggleStar(int id)
    {
        await _msgRepo.ToggleStarAsync(id);
        return Ok(new { message = "Star toggled" });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var msg = await _msgRepo.GetByIdAsync(id);
        if (msg == null) return NotFound();

        if (msg.ReceiverId == userId)
            await _msgRepo.DeleteForReceiverAsync(id);
        else if (msg.SenderId == userId)
            await _msgRepo.DeleteForSenderAsync(id);

        return Ok(new { message = "Message deleted" });
    }

    [HttpGet("unread-count")]
    public async Task<ActionResult<int>> GetUnreadCount()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        return Ok(await _msgRepo.GetUnreadCountAsync(userId));
    }
}
