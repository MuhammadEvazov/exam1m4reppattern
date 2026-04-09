using System;
using Application.DTOs.Category;
using Application.Interfaces.Repositories;
using Application.Result;
using Domain;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CategoryRepository(DataContext context) : ICategoryRepository
{

    public async Task<PageResult<Category>> GetAllAsync(GetCategoryFilterDto filter)
    {
        var query = context.Categories.AsQueryable();

        if (string.IsNullOrEmpty(filter.Name))
        {
            query = query.Where(c => c.Name.ToLower().Contains(filter.Name.ToLower().Trim()));
        }

        var totalCount = await query.CountAsync();

        var categories = await query
        .Skip((filter.Page - 1) * filter.PageSize)
        .Take(filter.PageSize)
        .AsNoTracking()
        .ToListAsync();

        return PageResult<Category>.Ok(categories, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await context.Categories
                        .AsNoTracking()
                        .FirstOrDefaultAsync(category => category.Id == id);
    }

    public async Task<Category> AddAsync(Category category)
    {
        await context.Categories.AddAsync(category);
        await context.SaveChangesAsync();
        return category;
    }

    public async Task<int> DeleteAsync(Category category)
    {
        context.Categories.Remove(category);
        return await context.SaveChangesAsync();
    }

    public async Task<int> UpdateAsync(Category category)
    {
        context.Categories.Update(category);
        return await context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await context.Categories.AnyAsync(category => category.Name.ToLower() == name.ToLower().Trim());
    }

    public async Task<List<Category>> GetAllWithBooksAsync()
        {
            return await context.Categories
                                 .Include(c => c.Books)
                                 .AsNoTracking()
                                 .ToListAsync();
        }



    public Task<int> GetTotalBooksAsync()
    {
        return context.Books.CountAsync();
    }

    public Task<int> GetTotalMembersAsync()
    {
        return context.Members.CountAsync();
    }

    public Task<int> GetActiveBorrowsAsync()
    {
        return context.Borrows.CountAsync(b => b.ReturnDate == null);
    }

    public async Task<decimal> GetTotalRevenueAsync()
    {
        return await context.Borrows
            .Where(b => b.ReturnDate != null)
            .Include(b => b.Book)
            .SumAsync(b => b.Book!.Price);
    }
}
