using System.ComponentModel.DataAnnotations;

namespace EmpMgmtSys.Core.DTOs;

public class ComposeMessageDto
{
    [Required]
    public List<int> ReceiverIds { get; set; } = new();

    [Required]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;

    public int? ParentMessageId { get; set; }
}
