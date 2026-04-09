using System;

namespace Application.DTOs.Book;

public class TopBorrowedBookDto
{
    public string BookTitle { get; set; } = null!;
    public int TotalBorrows { get; set; }
}
