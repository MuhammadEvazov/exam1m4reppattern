using System;

namespace Application.DTOs.Borrow;

public class MonthlyBorrowDto
{
    public string Month { get; set; } = null!; 
    public int Count { get; set; }
}
