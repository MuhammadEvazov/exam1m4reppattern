using System;
using Application.DTOs.Book;
using Application.Result;

namespace Application.Interfaces.Services;

public interface IBookService
{
    Task<Result<List<GetBookDto>>> GetAllAsync(GetBookFilterDto filter);
    Task<Result<GetBookDto?>> GetByIdAsync(int id);
    Task<Result<CreateBookResponseDto>> CreateAsync(CreateBookDto dto);
    Task<Result<int>> UpdateAsync(int id, UpdaateBookDto dto);
    Task<Result<bool>> DeleteAsync(int id);

    Task<Result<BookStatisticsDto>> GetStatisticsAsync();
    Task<Result<List<TopBorrowedBookDto>>> GetTopBorrowedBooksAsync();
    Task<Result<BookDetailsDto?>> GetBookDetailsAsync(int id);
    
  


}
