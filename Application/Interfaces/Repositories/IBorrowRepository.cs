using System;
using Application.DTOs.Book;
using Application.DTOs.Borrow;
using Application.Result;
using Domain;

namespace Application.Interfaces.Repositories;

public interface IBorrowRepository
{
    Task<PageResult<Borrow>> GetAllAsync(GetBorrowFilterDto filter);
    Task<Borrow?> GetByIdAsync(int id);
    Task<Borrow> AddAsync(Borrow borrow);
    Task<int> UpdateAsync(Borrow borrow);
    Task<int> DeleteAsync(Borrow borrow);

    Task<int> GetBookByIdAsync(int bookId);
    Task<int> GetMemberByIdAsync(int memberId);

    Task<List<Borrow>> GetActiveBorrowsAsync();
    Task<List<Borrow>> GetBorrowHistoryByMemberIdAsync(int memberId);
    Task<List<MonthlyBorrowDto>> GetMonthlyBorrowsAsync();

}
