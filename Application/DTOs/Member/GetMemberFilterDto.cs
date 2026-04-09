using System;
using Application.Result;

namespace Application.DTOs.Member;

public class GetMemberFilterDto : PageRequest
{
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public DateTime? RegisteredFrom { get; set; }
    public DateTime? RegisteredTo { get; set; }
}
