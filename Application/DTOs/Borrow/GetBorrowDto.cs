using System;

namespace Application.DTOs.Borrow;

public class GetBorrowDto
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public string? MemberName { get; set; } 
    public int BookId { get; set; }
    public string? BookTitle { get; set; } 
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}
