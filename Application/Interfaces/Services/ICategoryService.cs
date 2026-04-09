using System;
using Application.DTOs.Category;
using Application.Result;

namespace Application.Interfaces.Services;

public interface ICategoryService
{
    Task<Result<List<GetCategoryDto>>> GetAllAsync(GetCategoryFilterDto filter);
    Task<Result<GetCategoryDto?>> GetByIdAsync(int id);
    Task<Result<CreateCategoryResponseDto>> CreateAsync(CreateCategoryDto dto);
    Task<Result<int>> UpdateAsync(int id, UpdateCategoryDto dto);
    Task<Result<bool>> DeleteAsync(int id);

    Task<Result<List<CategoryWithBooksDto>>> GetCategoriesWithBooksAsync();



    Task<Result<DashboardStatisticsDto>> GetStatisticsAsync();
}
