using EmpMgmtSys.Core.Enums;

namespace EmpMgmtSys.Core.Models;

public class Letter
{
    public int Id { get; set; }
    public int IssuedToUserId { get; set; }
    public int IssuedByUserId { get; set; }
    public LetterType LetterType { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime IssuedDate { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation helpers
    public string? IssuedToName { get; set; }
    public string? IssuedByName { get; set; }
}
