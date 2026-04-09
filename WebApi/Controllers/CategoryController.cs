using System;
using Application.DTOs.Category;
using Application.Interfaces.Services;
using Application.Result;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoryController(ICategoryService _categoryService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetCategoryFilterDto filter)
    {
        var categories = await _categoryService.GetAllAsync(filter);
        return Ok(categories);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        return Ok(category);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoryDto dto)
    {
        var category = await _categoryService.CreateAsync(dto);
        if (category is null)
        {
            return BadRequest();
        }

        return !category.isSuccess ? HandleError(category) : Created("", category);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateCategoryDto dto)
    {
        var result = await _categoryService.UpdateAsync(id, dto);
        if (result is null)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _categoryService.DeleteAsync(id);
        if (result is null)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpGet("with-books")]
    public async Task<IActionResult> GetCategoriesWithBooks()
    {
        var result = await _categoryService.GetCategoriesWithBooksAsync();

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {
        var result = await _categoryService.GetStatisticsAsync();

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }


    private IActionResult HandleError<T>(Result<T> result)
    {
        if (result.isSuccess)
            return Ok(result.Data);

        return result.ErrorType switch
        {
            ErrorType.NotFound => NotFound(result.Error),
            ErrorType.NoChange => BadRequest(result.Error),
            ErrorType.Validation => BadRequest(result.Error),
            ErrorType.Conflict => Conflict(result.Error),
            ErrorType.Unauthorized => Unauthorized(result.Error),
            _ => StatusCode(500, result.Error)
        };
    }
}
