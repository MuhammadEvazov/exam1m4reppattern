using System;
using Application.Result;

namespace Application.DTOs.Book;

public class GetBookFilterDto : PageRequest
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? PublisherYear { get; set; }
    public int? CategoryId { get; set; }
    
}
