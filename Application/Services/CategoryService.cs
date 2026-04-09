using System;
using Application.DTOs.Book;
using Application.DTOs.Category;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Result;
using Domain;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CategoryService : ICategoryService
{

    private readonly ICategoryRepository _categoryRepository;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(ILogger<CategoryService> logger, ICategoryRepository categoryRepository)
    {
        _logger = logger;
        _categoryRepository = categoryRepository;
    }
    public async Task<Result<CreateCategoryResponseDto>> CreateAsync(CreateCategoryDto dto)
    {
        if(string.IsNullOrWhiteSpace(dto.Name))
        {
            return Result<CreateCategoryResponseDto>.Fail("Name is required", ErrorType.Validation);
        }

        var exists = await _categoryRepository.ExistsByNameAsync(dto.Name);
        if(exists)        {
            return Result<CreateCategoryResponseDto>.Fail("Category with the same name already exists", ErrorType.Conflict);
        }

        _logger.LogInformation("Creating category with name: {Name}", dto.Name);
        var newCategory = new Category
        {
            Name = dto.Name,
            Description = dto.Description
        };

        await _categoryRepository.AddAsync(newCategory);

        _logger.LogInformation("Category created with ID: {Id}", newCategory.Id);

        return Result<CreateCategoryResponseDto>.Ok(new CreateCategoryResponseDto
        {
            Id = newCategory.Id,
            Name = newCategory.Name,
            Description = newCategory.Description
        });
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        _logger.LogInformation("Deleting category with ID: {Id}", id);
        var entity = await _categoryRepository.GetByIdAsync(id);
        if (entity == null)
        {
            _logger.LogWarning("Category with ID: {Id} not found for deletion", id);
            return Result<bool>.Fail("Category not found", ErrorType.NotFound);
        }

        await _categoryRepository.DeleteAsync(entity);

        _logger.LogInformation("Category with ID: {Id} deleted successfully", id);

        return Result<bool>.Ok(true);
    }

    public async Task<Result<List<GetCategoryDto>>> GetAllAsync(GetCategoryFilterDto filter)
    {
        _logger.LogInformation("Retrieving categories with filter: {@Filter}", filter);
        var category = await _categoryRepository.GetAllAsync(filter);

        var dto = category.Items.Select(c => new GetCategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description
        }).ToList();

        return Result<List<GetCategoryDto>>.Ok(dto);

    }

    public async Task<Result<GetCategoryDto?>> GetByIdAsync(int id)
    {
        _logger.LogInformation("Retrieving category with ID: {Id}", id);
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
        {
            _logger.LogWarning("Category with ID: {Id} not found", id);
            return Result<GetCategoryDto?>.Fail("Category not found", ErrorType.NotFound);
        }

        var dto = new GetCategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };

        return Result<GetCategoryDto?>.Ok(dto);
    }

    public async Task<Result<int>> UpdateAsync(int id, UpdateCategoryDto dto)
    {

        _logger.LogInformation("Updating category with ID: {Id}", id);
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
        {
            _logger.LogWarning("Category with ID: {Id} not found for update", id);
            return Result<int>.Fail("Category not found", ErrorType.NotFound);
        }

        if(string.IsNullOrWhiteSpace(dto.Name))
        {
            return Result<int>.Fail("Name is required", ErrorType.Validation);
        }

        category.Name = dto.Name;
        category.Description = dto.Description;
        
        var result = await _categoryRepository.UpdateAsync(category);
        if (result == 0)
        {
            _logger.LogWarning("No changes were made to category with ID: {Id}", id);
            return Result<int>.Fail("No changes were made", ErrorType.NoChange);
        }

        _logger.LogInformation("Category with ID: {Id} updated successfully", id);
        return Result<int>.Ok(result);
    }

     public async Task<Result<List<CategoryWithBooksDto>>> GetCategoriesWithBooksAsync()
    {
        var categories = await _categoryRepository.GetAllWithBooksAsync();

        var dto = categories.Select(c => new CategoryWithBooksDto
        {
            CategoryId = c.Id,
            CategoryName = c.Name,
            Books = c.Books!.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Price = b.Price
            }).ToList()
        }).ToList();

        return Result<List<CategoryWithBooksDto>>.Ok(dto);
    }


    public async Task<Result<DashboardStatisticsDto>> GetStatisticsAsync()
    {
        _logger.LogInformation("Getting dashboard statistics");

        var totalBooksTask = _categoryRepository.GetTotalBooksAsync();
        var totalMembersTask = _categoryRepository.GetTotalMembersAsync();
        var activeBorrowsTask = _categoryRepository.GetActiveBorrowsAsync();
        var totalRevenueTask = _categoryRepository.GetTotalRevenueAsync();

        await Task.WhenAll(totalBooksTask, totalMembersTask, activeBorrowsTask, totalRevenueTask);

        var dto = new DashboardStatisticsDto
        {
            TotalBooks = totalBooksTask.Result,
            TotalMembers = totalMembersTask.Result,
            ActiveBorrows = activeBorrowsTask.Result,
            TotalRevenue = totalRevenueTask.Result
        };

        return Result<DashboardStatisticsDto>.Ok(dto);
    }
}
