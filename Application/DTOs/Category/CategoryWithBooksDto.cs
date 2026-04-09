using System;
using Application.DTOs.Book;

namespace Application.DTOs.Category;

public class CategoryWithBooksDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public List<BookDto> Books { get; set; } = new();
}
