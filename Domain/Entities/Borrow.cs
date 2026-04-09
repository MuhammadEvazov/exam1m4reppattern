using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain;

public class Borrow
{
    [Key]
    public int Id { get; set; }

    [ForeignKey("Members")]
    public int MemberId { get; set; }

    [ForeignKey("Books")]
    public int BookId { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public Member? Member { get; set; }
    public Book? Book { get; set; }
}
