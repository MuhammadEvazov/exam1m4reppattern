using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Member;

public class CreateMemberDto
{
    [Required]
    [MaxLength(50)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
