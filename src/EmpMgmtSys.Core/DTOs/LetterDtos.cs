using System.ComponentModel.DataAnnotations;
using EmpMgmtSys.Core.Enums;

namespace EmpMgmtSys.Core.DTOs;

public class CreateLetterDto
{
    [Required]
    public int IssuedToUserId { get; set; }

    [Required]
    public LetterType LetterType { get; set; }

    [Required]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;
}
