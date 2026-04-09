using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Book;

public class UpdaateBookDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Author { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }

    [Required]
    public int PublisherYear { get; set; }

    [Required]
    public int CategoryId { get; set; }
}
