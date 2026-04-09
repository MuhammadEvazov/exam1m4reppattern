using System;
using Application.DTOs.Book;
using Application.DTOs.Borrow;
using Application.Interfaces.Services;
using Application.Result;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/borrows")]
public class BorrowController(IBorrowService _borrowService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetBorrowFilterDto filter)
    {
        var Borrows = await _borrowService.GetAllAsync(filter);
        return Ok(Borrows);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var Borrow = await _borrowService.GetByIdAsync(id);
        if (Borrow is null)
        {
            return NotFound();
        }

        return Ok(Borrow);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBorrowDto dto)
    {
        var Borrow = await _borrowService.CreateAsync(dto);
        if (Borrow is null)
        {
            return BadRequest();
        }

        return !Borrow.isSuccess ? HandleError(Borrow) : Created("", Borrow);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateBorrowDto dto)
    {
        var result = await _borrowService.UpdateAsync(id, dto);
        if (result is null)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _borrowService.DeleteAsync(id);
        if (result is null)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {

        var result = await _borrowService.GetActiveBorrowsAsync();

        if (result is null)
        {
            return NotFound();
        }
        return Ok(result);
    }


    [HttpGet("history")]
    public async Task<IActionResult> GetHistory([FromQuery] int memberId)
    {
        var result = await _borrowService.GetBorrowHistoryAsync(memberId);

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }


    [HttpGet("monthly-borrows")]
    public async Task<IActionResult> GetMonthlyBorrows()
    {
        var result = await _borrowService.GetMonthlyBorrowsAsync();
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
