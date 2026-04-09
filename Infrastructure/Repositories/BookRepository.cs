using System;
using Application.DTOs.Book;
using Application.DTOs.Category;
using Application.Interfaces.Repositories;
using Application.Result;
using Domain;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookRepository(DataContext context) : IBookRepository
{

   public async Task<PageResult<Book>> GetAllAsync(GetBookFilterDto filter)
{
    filter ??= new GetBookFilterDto(); // защита от null filter

    var query = context.Books.AsQueryable();

    if (!string.IsNullOrWhiteSpace(filter.Title))
    {
        var titleFilter = filter.Title.ToLower().Trim();
        query = query.Where(c => c.Title.ToLower().Contains(titleFilter));
    }

    if (!string.IsNullOrWhiteSpace(filter.Author))
    {
        var authorFilter = filter.Author.ToLower().Trim();
        query = query.Where(c => c.Author.ToLower().Contains(authorFilter));
    }

    if (filter.CategoryId != null)
    {
        query = query.Where(c => c.CategoryId == filter.CategoryId);
    }

    if (filter.MinPrice != null)
    {
        query = query.Where(c => c.Price >= filter.MinPrice);
    }

    if (filter.MaxPrice != null)
    {
        query = query.Where(c => c.Price <= filter.MaxPrice);
    }

    var totalCount = await query.CountAsync();

    var books = await query
        .Include(b => b.Category)
        .Skip((filter.Page - 1) * filter.PageSize)
        .Take(filter.PageSize)
        .AsNoTracking()
        .ToListAsync();

    return PageResult<Book>.Ok(books, totalCount, filter.Page, filter.PageSize);
}

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await context.Books
                        .AsNoTracking()
                        .Include(b => b.Category)
                        .FirstOrDefaultAsync(book => book.Id == id);
    }

    public async Task<Book> AddAsync(Book book)
    {
        await context.Books.AddAsync(book);
        await context.SaveChangesAsync();
        return book;
    }

    public async Task<int> DeleteAsync(Book book)
    {
        context.Books.Remove(book);
        return await context.SaveChangesAsync();
    }

    public async Task<int> UpdateAsync(Book book)
    {
        context.Books.Update(book);
        return await context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await context.Books.AnyAsync(Book => Book.Title.ToLower() == name.ToLower().Trim());
    }

    public Task<int> GetCategoryByIdAsync(int id)
    {
        return context.Categories
                        .AsNoTracking()
                        .Where(category => category.Id == id)
                        .Select(category => category.Id)
                        .FirstOrDefaultAsync();
    }

    public async Task<BookStatisticsDto> GetStatisticsAsync()
    {
        var totalBooks = await context.Books.CountAsync();
        var averagePrice = await context.Books.AverageAsync(b => (decimal?)b.Price) ?? 0;
        var totalBorrows = await context.Borrows.CountAsync();

        return new BookStatisticsDto
        {
            TotalBooks = totalBooks,
            AveragePrice = Math.Round(averagePrice, 2),
            TotalBorrows = totalBorrows
        };
    }


    public async Task<List<TopBorrowedBookDto>> GetTopBorrowedBooksAsync(int count)
    {
        return await context.Borrows
            .Include(b => b.Book)
            .GroupBy(b => new { b.BookId, b.Book!.Title })
            .Select(g => new TopBorrowedBookDto
            {
                BookTitle = g.Key.Title,
                TotalBorrows = g.Count()
            })
            .OrderByDescending(x => x.TotalBorrows)
            .Take(count)
            .ToListAsync();
    }



    public async Task<Book?> GetBookWithDetailsAsync(int id)
    {
        return await context.Books
            .Include(b => b.Category)
            .Include(b => b.Borrows)
                .ThenInclude(br => br.Member)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);
    }
}
