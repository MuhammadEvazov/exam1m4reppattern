using System;
using Application.DTOs.Category;
using Application.Result;
using Domain;

namespace Application.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task<PageResult<Category>> GetAllAsync(GetCategoryFilterDto filter);
    Task<Category?> GetByIdAsync(int id);
    Task<Category> AddAsync(Category category);
    Task<int> UpdateAsync(Category category);
    Task<int> DeleteAsync(Category category);
    Task<bool> ExistsByNameAsync(string name);

    Task<List<Category>> GetAllWithBooksAsync();



    Task<int> GetTotalBooksAsync();
    Task<int> GetTotalMembersAsync();
    Task<int> GetActiveBorrowsAsync();
    Task<decimal> GetTotalRevenueAsync();
}
