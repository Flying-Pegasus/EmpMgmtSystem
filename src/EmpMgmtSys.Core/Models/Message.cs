namespace EmpMgmtSys.Core.Models;

public class Message
{
    public int Id { get; set; }
    public int SenderId { get; set; }
    public int ReceiverId { get; set; }
    public int? ParentMessageId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public bool IsStarred { get; set; }
    public bool IsDeletedBySender { get; set; }
    public bool IsDeletedByReceiver { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation helpers
    public string? SenderName { get; set; }
    public string? ReceiverName { get; set; }
    public string? SenderEmail { get; set; }
    public string? ReceiverEmail { get; set; }
}
