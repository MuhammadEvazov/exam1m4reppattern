using System;
using Application.DTOs.Book;
using Application.DTOs.Category;
using Application.Result;
using Domain;

namespace Application.Interfaces.Repositories;

public interface IBookRepository
{
    Task<PageResult<Book>> GetAllAsync(GetBookFilterDto filter);
    Task<Book?> GetByIdAsync(int id);
    Task<Book> AddAsync(Book book);
    Task<int> UpdateAsync(Book book);
    Task<int> DeleteAsync(Book book);
    Task<bool> ExistsByNameAsync(string name);

    Task<int> GetCategoryByIdAsync(int categoryId);

    Task<BookStatisticsDto> GetStatisticsAsync();
    Task<List<TopBorrowedBookDto>> GetTopBorrowedBooksAsync(int count);
    Task<Book?> GetBookWithDetailsAsync(int id);


}
