using System;
using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Member
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }

    public ICollection<Book>? Books { get; set; }
    public ICollection<Borrow>? Borrows { get; set; }
    
}
