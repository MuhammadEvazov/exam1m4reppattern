using System;

namespace Application.DTOs.Book;

public class CreateBorrowResponseDto
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public int BookId { get; set; }
    public DateTime BorrowDate { get; set; }
}
