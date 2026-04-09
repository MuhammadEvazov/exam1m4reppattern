using System;
using Application.DTOs.Book;
using Application.DTOs.Borrow;
using Application.Result;

namespace Application.Interfaces.Services;

public interface IBorrowService
{
    Task<Result<List<GetBorrowDto>>> GetAllAsync(GetBorrowFilterDto filter);
    Task<Result<GetBorrowDto?>> GetByIdAsync(int id);
    Task<Result<CreateBorrowResponseDto>> CreateAsync(CreateBorrowDto dto);
    Task<Result<int>> UpdateAsync(int id, UpdateBorrowDto dto);
    Task<Result<bool>> DeleteAsync(int id);

    Task<Result<List<BorrowActiveDto>>> GetActiveBorrowsAsync();
    Task<Result<List<BorrowHistoryDto>>> GetBorrowHistoryAsync(int memberId);
    Task<Result<List<MonthlyBorrowDto>>> GetMonthlyBorrowsAsync();
}
