using System;

namespace Application.DTOs.Book;

public class Top3ReaderDto
{
    public int MemberId { get; set; }
    public string FullName { get; set; } = null!;
    public int TotalBorrows { get; set; }
}
