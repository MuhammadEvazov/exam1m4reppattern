using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain;

public class Book
{
    [Key]
    public int Id { get; set; }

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
    [ForeignKey("Category")]
    public int CategoryId { get; set; }

    [InverseProperty("Books")]
    public Category? Category { get; set; }
    public ICollection<Borrow> Borrows { get; set; } = [];
}
