using System;
using Application.DTOs.Book;
using Application.DTOs.Borrow;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Result;
using Domain;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class BookService : IBookService
{

    private readonly IBookRepository _bookRepository;
    private readonly ILogger<BookService> _logger;

    public BookService(ILogger<BookService> logger, IBookRepository bookRepository)
    {
        _logger = logger;
        _bookRepository = bookRepository;
    }
    public async Task<Result<CreateBookResponseDto>> CreateAsync(CreateBookDto dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.Title))
        {
            return Result<CreateBookResponseDto>.Fail("Title is required", ErrorType.Validation);
        }

        if (!string.IsNullOrWhiteSpace(dto.Author))
        {
            return Result<CreateBookResponseDto>.Fail("Author is required", ErrorType.Validation);
        }

        if (dto.Price <= 0)
        {
            return Result<CreateBookResponseDto>.Fail("Price must be greater than zero", ErrorType.Validation);
        }

        if (dto.PublisherYear <= 0 || dto.PublisherYear > DateTime.Now.Year)
        {
            return Result<CreateBookResponseDto>.Fail("Publisher Year must be greater than zero and not in the future", ErrorType.Validation);
        }

        if (dto.CategoryId <= 0)
        {
            return Result<CreateBookResponseDto>.Fail("CategoryId must be greater than zero", ErrorType.Validation);
        }

        var categoryExists = await _bookRepository.GetCategoryByIdAsync(dto.CategoryId);
        if (categoryExists == 0)
        {
            return Result<CreateBookResponseDto>.Fail("Category not found", ErrorType.NotFound);
        }

        var exists = await _bookRepository.ExistsByNameAsync(dto.Title);
        if (exists)
        {
            return Result<CreateBookResponseDto>.Fail("Book with the same title already exists", ErrorType.Conflict);
        }


        _logger.LogInformation("Creating Book with title: {Title}", dto.Title);
        var newBook = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            Price = dto.Price,
            CategoryId = dto.CategoryId
        };

        await _bookRepository.AddAsync(newBook);

        _logger.LogInformation("Book created with ID: {Id}", newBook.Id);

        return Result<CreateBookResponseDto>.Ok(new CreateBookResponseDto
        {
            Id = newBook.Id,
            Title = newBook.Title,
            Author = newBook.Author,
            Price = newBook.Price,
            CategoryId = newBook.CategoryId
        });
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        _logger.LogInformation("Deleting Book with ID: {Id}", id);
        var entity = await _bookRepository.GetByIdAsync(id);
        if (entity == null)
        {
            _logger.LogWarning("Book with ID: {Id} not found for deletion", id);
            return Result<bool>.Fail("Book not found", ErrorType.NotFound);
        }

        await _bookRepository.DeleteAsync(entity);

        _logger.LogInformation("Book with ID: {Id} deleted successfully", id);

        return Result<bool>.Ok(true);
    }

    public async Task<Result<List<GetBookDto>>> GetAllAsync(GetBookFilterDto filter)
    {
        _logger.LogInformation("Retrieving categories with filter: {@Filter}", filter);
        var Book = await _bookRepository.GetAllAsync(filter);

        var dto = Book.Items.Select(c => new GetBookDto
        {
            Id = c.Id,
            Title = c.Title,
            Author = c.Author,
            Price = c.Price,
            CategoryId = c.CategoryId,
            CategoryName = c.Category != null ? c.Category.Name : null
        }).ToList();

        return Result<List<GetBookDto>>.Ok(dto);

    }

    public async Task<Result<GetBookDto?>> GetByIdAsync(int id)
    {
        _logger.LogInformation("Retrieving Book with ID: {Id}", id);
        var Book = await _bookRepository.GetByIdAsync(id);
        if (Book == null)
        {
            _logger.LogWarning("Book with ID: {Id} not found", id);
            return Result<GetBookDto?>.Fail("Book not found", ErrorType.NotFound);
        }

        var dto = new GetBookDto
        {
            Id = Book.Id,
            Title = Book.Title,
            Author = Book.Author,
            Price = Book.Price,
            CategoryId = Book.CategoryId,
            CategoryName = Book.Category != null ? Book.Category.Name : null
        };

        return Result<GetBookDto?>.Ok(dto);
    }

    public async Task<Result<int>> UpdateAsync(int id, UpdaateBookDto dto)
    {

        _logger.LogInformation("Updating Book with ID: {Id}", id);
        var Book = await _bookRepository.GetByIdAsync(id);

        if (Book == null)
        {
            _logger.LogWarning("Book with ID: {Id} not found for update", id);
            return Result<int>.Fail("Book not found", ErrorType.NotFound);
        }

        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            return Result<int>.Fail("Title is required", ErrorType.Validation);
        }

        if (string.IsNullOrWhiteSpace(dto.Author))
        {
            return Result<int>.Fail("Author is required", ErrorType.Validation);
        }

        if (dto.Price <= 0)
        {
            return Result<int>.Fail("Price must be greater than zero", ErrorType.Validation);
        }

        if (dto.PublisherYear <= 0 || dto.PublisherYear > DateTime.Now.Year)
        {
            return Result<int>.Fail("Publisher Year must be greater than zero and not in the future", ErrorType.Validation);
        }

        Book.Title = dto.Title;
        Book.Author = dto.Author;
        Book.Price = dto.Price;
        Book.CategoryId = dto.CategoryId;

        var result = await _bookRepository.UpdateAsync(Book);
        if (result == 0)
        {
            _logger.LogWarning("No changes were made to Book with ID: {Id}", id);
            return Result<int>.Fail("No changes were made", ErrorType.NoChange);
        }

        _logger.LogInformation("Book with ID: {Id} updated successfully", id);
        return Result<int>.Ok(result);
    }


    public async Task<Result<BookStatisticsDto>> GetStatisticsAsync()
    {
        _logger.LogInformation("Retrieving book statistics");
        var stats = await _bookRepository.GetStatisticsAsync();
        return Result<BookStatisticsDto>.Ok(stats);
    }

    public async Task<Result<List<TopBorrowedBookDto>>> GetTopBorrowedBooksAsync()
    {
        _logger.LogInformation("Getting top borrowed books");

        var books = await _bookRepository.GetTopBorrowedBooksAsync(5);

        return Result<List<TopBorrowedBookDto>>.Ok(books);
    }



     public async Task<Result<BookDetailsDto?>> GetBookDetailsAsync(int id)
    {
        if (id <= 0)
            return Result<BookDetailsDto?>.Fail("Invalid id", ErrorType.Validation);

        var book = await _bookRepository.GetBookWithDetailsAsync(id);

        if (book == null)
            return Result<BookDetailsDto?>.Fail("Book not found", ErrorType.NotFound);

        var dto = new BookDetailsDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Price = book.Price,
            Category = book.Category?.Name ?? "Unknown",

            Borrows = book.Borrows.Select(b => new BorrowHistoryItemDto
            {
                Id = b.Id,
                MemberId = b.MemberId,
                MemberName = b.Member?.FullName ?? "Unknown",
                BorrowDate = b.BorrowDate,
                ReturnDate = b.ReturnDate
            }).ToList()
        };

        return Result<BookDetailsDto?>.Ok(dto);
    }
}
