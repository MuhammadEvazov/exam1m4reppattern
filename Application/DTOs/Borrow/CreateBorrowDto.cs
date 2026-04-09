using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Book;

public class CreateBorrowDto
{
    [Required]
    public int MemberId { get; set; }

    [Required]
    public int BookId { get; set; }

    public DateTime BorrowDate { get; set; } = DateTime.UtcNow;
}
