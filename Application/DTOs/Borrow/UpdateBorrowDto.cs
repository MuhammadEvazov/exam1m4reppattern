using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Book;

public class UpdateBorrowDto
{
    [Required]
    public int MemberId { get; set; }

    [Required]
    public int BookId { get; set; }

    [Required]
    public DateTime BorrowDate { get; set; }

    public DateTime? ReturnDate { get; set; }
}
