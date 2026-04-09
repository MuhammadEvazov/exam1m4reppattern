using System;
using Application.Result;

namespace Application.DTOs.Category;

public class GetCategoryFilterDto : PageRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

}
