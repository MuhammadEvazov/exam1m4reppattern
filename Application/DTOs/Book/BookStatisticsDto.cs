using System;

namespace Application.DTOs.Book;

public class BookStatisticsDto
{
    public int TotalBooks { get; set; }
    public decimal AveragePrice { get; set; }
    public int TotalBorrows { get; set; }
}
