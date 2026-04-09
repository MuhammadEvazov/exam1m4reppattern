using System;
using Application.DTOs.Book;
using Application.DTOs.Borrow;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Result;
using Domain;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class BorrowService : IBorrowService
{

    private readonly IBorrowRepository _borrowRepository;
    private readonly ILogger<BorrowService> _logger;

    public BorrowService(ILogger<BorrowService> logger, IBorrowRepository borrowRepository)
    {
        _logger = logger;
        _borrowRepository = borrowRepository;
    }
    public async Task<Result<CreateBorrowResponseDto>> CreateAsync(CreateBorrowDto dto)
    {
        if (dto.BorrowDate > DateTime.Now)
            return Result<CreateBorrowResponseDto>.Fail("BorrowDate must not be in the future", ErrorType.Validation);

        if (dto.BookId <= 0)
            return Result<CreateBorrowResponseDto>.Fail("BookId must be greater than zero", ErrorType.Validation);

        if (dto.MemberId <= 0)
            return Result<CreateBorrowResponseDto>.Fail("MemberId must be greater than zero", ErrorType.Validation);

        var book = await _borrowRepository.GetBookByIdAsync(dto.BookId);
        if (book == null)
            return Result<CreateBorrowResponseDto>.Fail("Book not found", ErrorType.NotFound);

        var member = await _borrowRepository.GetMemberByIdAsync(dto.MemberId);
        if (member == null)
            return Result<CreateBorrowResponseDto>.Fail("Member not found", ErrorType.NotFound);

        var newBorrow = new Borrow
        {
            BookId = dto.BookId,
            MemberId = dto.MemberId,
            BorrowDate = dto.BorrowDate
        };

        await _borrowRepository.AddAsync(newBorrow);

        _logger.LogInformation("Borrow created with ID: {Id}", newBorrow.Id);

        return Result<CreateBorrowResponseDto>.Ok(new CreateBorrowResponseDto
        {
            Id = newBorrow.Id,
            BookId = dto.BookId,
            MemberId = dto.MemberId,
            BorrowDate = newBorrow.BorrowDate
        });
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        _logger.LogInformation("Deleting Borrow with ID: {Id}", id);

        var entity = await _borrowRepository.GetByIdAsync(id);
        if (entity == null)
        {
            _logger.LogWarning("Borrow with ID: {Id} not found for deletion", id);
            return Result<bool>.Fail("Borrow not found", ErrorType.NotFound);
        }

        await _borrowRepository.DeleteAsync(entity);

        _logger.LogInformation("Borrow with ID: {Id} deleted successfully", id);

        return Result<bool>.Ok(true);
    }

    public async Task<Result<List<GetBorrowDto>>> GetAllAsync(GetBorrowFilterDto filter)
    {
        _logger.LogInformation("Retrieving categories with filter: {@Filter}", filter);
        var Borrow = await _borrowRepository.GetAllAsync(filter);

        var dto = Borrow.Items.Select(c => new GetBorrowDto
        {
            Id = c.Id,
            MemberId = c.MemberId,
            MemberName = c.Member != null ? c.Member.FullName : null,
            BookId = c.BookId,
            BookTitle = c.Book != null ? c.Book.Title : null,
            BorrowDate = c.BorrowDate,
            ReturnDate = c.ReturnDate
        }).ToList();

        return Result<List<GetBorrowDto>>.Ok(dto);

    }

    public async Task<Result<GetBorrowDto?>> GetByIdAsync(int id)
    {
        _logger.LogInformation("Retrieving Borrow with ID: {Id}", id);
        var Borrow = await _borrowRepository.GetByIdAsync(id);
        if (Borrow == null)
        {
            _logger.LogWarning("Borrow with ID: {Id} not found", id);
            return Result<GetBorrowDto?>.Fail("Borrow not found", ErrorType.NotFound);
        }

        var dto = new GetBorrowDto
        {
            Id = Borrow.Id,
            MemberId = Borrow.MemberId,
            MemberName = Borrow.Member != null ? Borrow.Member.FullName : null,
            BookId = Borrow.BookId,
            BookTitle = Borrow.Book != null ? Borrow.Book.Title : null,
            BorrowDate = Borrow.BorrowDate,
            ReturnDate = Borrow.ReturnDate
        };

        return Result<GetBorrowDto?>.Ok(dto);
    }

    public async Task<Result<int>> UpdateAsync(int id, UpdateBorrowDto dto)
    {

        _logger.LogInformation("Updating Borrow with ID: {Id}", id);
        var Borrow = await _borrowRepository.GetByIdAsync(id);

        if (Borrow == null)
        {
            _logger.LogWarning("Borrow with ID: {Id} not found for update", id);
            return Result<int>.Fail("Borrow not found", ErrorType.NotFound);
        }

        if (dto.BorrowDate > DateTime.Now)
        {
            return Result<int>.Fail("BorrowDate must not in the future", ErrorType.Validation);
        }

        if (dto.BookId <= 0)
        {
            return Result<int>.Fail("BookId must be greater than zero", ErrorType.Validation);
        }

        if (dto.MemberId <= 0)
        {
            return Result<int>.Fail("MemberId must be greater than zero", ErrorType.Validation);
        }

        var bookExists = await _borrowRepository.GetBookByIdAsync(dto.BookId);
        if (bookExists == 0)
        {
            return Result<int>.Fail("Book not found", ErrorType.NotFound);
        }

        var memberExists = await _borrowRepository.GetMemberByIdAsync(dto.MemberId);
        if (memberExists == 0)
        {
            return Result<int>.Fail("Member not found", ErrorType.NotFound);
        }

        Borrow.BookId = dto.BookId;
        Borrow.MemberId = dto.MemberId;
        Borrow.BorrowDate = dto.BorrowDate;
        Borrow.ReturnDate = dto.ReturnDate;

        var result = await _borrowRepository.UpdateAsync(Borrow);
        if (result == 0)
        {
            _logger.LogWarning("No changes were made to Borrow with ID: {Id}", id);
            return Result<int>.Fail("No changes were made", ErrorType.NoChange);
        }

        _logger.LogInformation("Borrow with ID: {Id} updated successfully", id);
        return Result<int>.Ok(result);
    }

     public async Task<Result<List<BorrowActiveDto>>> GetActiveBorrowsAsync()
    {
        _logger.LogInformation("Retrieving active borrows");

        var borrows = await _borrowRepository.GetActiveBorrowsAsync();

        var dto = borrows.Select(b => new BorrowActiveDto
        {
            Id = b.Id,
            BookId = b.BookId,
            BookTitle = b.Book?.Title ?? "Unknown",
            MemberId = b.MemberId,
            MemberName = b.Member?.FullName ?? "Unknown",
            BorrowDate = b.BorrowDate
        }).ToList();

        return Result<List<BorrowActiveDto>>.Ok(dto);
    }


    public async Task<Result<List<BorrowHistoryDto>>> GetBorrowHistoryAsync(int memberId)
    {
        if (memberId <= 0)
            return Result<List<BorrowHistoryDto>>.Fail("Invalid memberId", ErrorType.Validation);

        var borrows = await _borrowRepository.GetBorrowHistoryByMemberIdAsync(memberId);

        var dto = borrows.Select(b => new BorrowHistoryDto
        {
            Id = b.Id,
            BookId = b.BookId,
            BookTitle = b.Book?.Title ?? "Unknown",
            MemberId = b.MemberId,
            MemberName = b.Member?.FullName ?? "Unknown",
            BorrowDate = b.BorrowDate,
            ReturnDate = b.ReturnDate
        }).ToList();

        return Result<List<BorrowHistoryDto>>.Ok(dto);
    }


     public async Task<Result<List<MonthlyBorrowDto>>> GetMonthlyBorrowsAsync()
    {
        _logger.LogInformation("Getting monthly borrows report");

        var result = await _borrowRepository.GetMonthlyBorrowsAsync();

        return Result<List<MonthlyBorrowDto>>.Ok(result);
    }
}
