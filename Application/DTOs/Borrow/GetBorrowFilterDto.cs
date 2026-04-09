using System;
using Application.Result;

namespace Application.DTOs.Book;

public class GetBorrowFilterDto : PageRequest
{
    public int? MemberId { get; set; }
    public int? BookId { get; set; }
    public DateTime? BorrowDateFrom { get; set; }
    public DateTime? BorrowDateTo { get; set; }
    public bool? IsReturned { get; set; }
}
