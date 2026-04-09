using System;

namespace Application.DTOs.Borrow;

public class BorrowHistoryDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = null!;
    public int MemberId { get; set; }
    public string MemberName { get; set; } = null!;
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}
