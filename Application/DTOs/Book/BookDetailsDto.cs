using System;
using Application.DTOs.Borrow;

namespace Application.DTOs.Book;

public class BookDetailsDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public decimal Price { get; set; }

    public string Category { get; set; } = null!;

    public List<BorrowHistoryItemDto> Borrows { get; set; } = [];
}
