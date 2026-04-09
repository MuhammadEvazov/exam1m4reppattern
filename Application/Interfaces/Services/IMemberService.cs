using System;
using Application.DTOs.Book;
using Application.DTOs.Member;
using Application.Result;

namespace Application.Interfaces.Services;

public interface IMemberService
{
    Task<Result<List<GetMemberDto>>> GetAllAsync(GetMemberFilterDto filter);
    Task<Result<GetMemberDto?>> GetByIdAsync(int id);
    Task<Result<CreateMemberResponseDto>> CreateAsync(CreateMemberDto dto);
    Task<Result<int>> UpdateAsync(int id, UpdateMemberDto dto);
    Task<Result<bool>> DeleteAsync(int id);


    Task<Result<List<Top3ReaderDto>>> GetTopReadersAsync();

}
