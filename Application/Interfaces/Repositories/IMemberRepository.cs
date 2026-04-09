using System;
using Application.DTOs.Book;
using Application.DTOs.Member;
using Application.Result;
using Domain;

namespace Application.Interfaces.Repositories;

public interface IMemberRepository
{
    Task<PageResult<Member>> GetAllAsync(GetMemberFilterDto filter);
    Task<Member?> GetByIdAsync(int id);
    Task<Member> AddAsync(Member member);
    Task<int> UpdateAsync(Member member);
    Task<int> DeleteAsync(Member member);
    Task<bool> ExistsByEmailAsync(string email);


    Task<List<Top3ReaderDto>> GetTopReadersAsync(int count);
}
