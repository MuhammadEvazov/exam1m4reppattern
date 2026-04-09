using System;
using Application.DTOs.Book;
using Application.DTOs.Borrow;
using Application.DTOs.Category;
using Application.Interfaces.Repositories;
using Application.Result;
using Domain;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BorrowRepository(DataContext context) : IBorrowRepository
{

    public async Task<PageResult<Borrow>> GetAllAsync(GetBorrowFilterDto filter)
    {
        var query = context.Borrows.AsQueryable();

        if (filter.BookId != null)
        {
            query = query.Where(c => c.BookId == filter.BookId);
        }

        if (filter.MemberId != null)
        {
            query = query.Where(c => c.MemberId == filter.MemberId);
        }

        if (filter.BorrowDateFrom != null)
        {
            query = query.Where(c => c.BorrowDate >= filter.BorrowDateFrom);
        }

        if (filter.BorrowDateTo != null)
        {
            query = query.Where(c => c.BorrowDate <= filter.BorrowDateTo);
        }

        var totalCount = await query.CountAsync();

        var borrows = await query
        .Skip((filter.Page - 1) * filter.PageSize)
        .Include(b => b.Book)
        .Include(b => b.Member)
        .Take(filter.PageSize)
        .AsNoTracking()
        .ToListAsync();

        return PageResult<Borrow>.Ok(borrows, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<Borrow?> GetByIdAsync(int id)
    {
        return await context.Borrows
                        .AsNoTracking()
                        .FirstOrDefaultAsync(borrow => borrow.Id == id);
    }

    public async Task<Borrow> AddAsync(Borrow borrow)
    {
        await context.Borrows.AddAsync(borrow);
        await context.SaveChangesAsync();
        return borrow;
    }

    public async Task<int> DeleteAsync(Borrow borrow)
    {
        context.Borrows.Remove(borrow);
        return await context.SaveChangesAsync();
    }

    public async Task<int> UpdateAsync(Borrow borrow)
    {
        context.Borrows.Update(borrow);
        return await context.SaveChangesAsync();
    }

    public Task<int> GetBookByIdAsync(int bookId)
    {
        return context.Borrows
                        .AsNoTracking()
                        .Where(book => book.Id == bookId)
                        .Select(book => book.Id)
                        .FirstOrDefaultAsync();
    }

    public Task<int> GetMemberByIdAsync(int memberId)
    {
        return context.Borrows
                        .AsNoTracking()
                        .Where(member => member.Id == memberId)
                        .Select(member => member.Id)
                        .FirstOrDefaultAsync();
    }

    public async Task<List<Borrow>> GetActiveBorrowsAsync()
    {
        return await context.Borrows
            .Where(b => b.ReturnDate == null)
            .Include(b => b.Book)
            .Include(b => b.Member)
            .AsNoTracking()
            .ToListAsync();
    }

     public async Task<List<Borrow>> GetBorrowHistoryByMemberIdAsync(int memberId)
    {
        return await context.Borrows
            .Where(b => b.MemberId == memberId)
            .Include(b => b.Book)
            .Include(b => b.Member)
            .OrderByDescending(b => b.BorrowDate)
            .AsNoTracking()
            .ToListAsync();
    }


     public async Task<List<MonthlyBorrowDto>> GetMonthlyBorrowsAsync()
    {
        var fromDate = DateTime.UtcNow.AddMonths(-6);

        var data = await context.Borrows
            .Where(b => b.BorrowDate >= fromDate)
            .GroupBy(b => new { b.BorrowDate.Year, b.BorrowDate.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count()
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToListAsync();

        return data.Select(x => new MonthlyBorrowDto
        {
            Month = $"{x.Year}-{x.Month:D2}",
            Count = x.Count
        }).ToList();
    }

}
