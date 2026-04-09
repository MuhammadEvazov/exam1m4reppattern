using System;
using Application.DTOs.Book;
using Application.Interfaces.Services;
using Application.Result;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/books")]
public class BookController : ControllerBase
{
    private readonly IBookService _bookService;

    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }


    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetBookFilterDto filter)
    {
        var books = await _bookService.GetAllAsync(filter);
        return Ok(books);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _bookService.GetByIdAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        return Ok(book);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBookDto dto)
    {
        var book = await _bookService.CreateAsync(dto);
        if (book is null)
        {
            return BadRequest();
        }

        return !book.isSuccess ? HandleError(book) : Created("", book);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdaateBookDto dto)
    {
        var result = await _bookService.UpdateAsync(id, dto);
        if (result is null)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _bookService.DeleteAsync(id);
        if (result is null)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {
        var result = await _bookService.GetStatisticsAsync();

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }


    [HttpGet("top-borrowed")]
    public async Task<IActionResult> GetTopBorrowed()
    {
        var result = await _bookService.GetTopBorrowedBooksAsync();

        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }



    [HttpGet("details/{id}")]
    public async Task<IActionResult> GetDetails(int id)
    {
        var result = await _bookService.GetBookDetailsAsync(id);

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
