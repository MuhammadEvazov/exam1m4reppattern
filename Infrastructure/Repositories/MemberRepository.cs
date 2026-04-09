using System;
using Application.DTOs.Member;
using Application.DTOs.Category;
using Application.Interfaces.Repositories;
using Application.Result;
using Domain;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Application.DTOs.Book;

namespace Infrastructure.Repositories;

public class MemberRepository(DataContext context) : IMemberRepository
{

    public async Task<PageResult<Member>> GetAllAsync(GetMemberFilterDto filter)
    {
        var query = context.Members.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.FullName))
        {
            query = query.Where(c => c.FullName.ToLower().Contains(filter.FullName!.ToLower().Trim()));
        }

        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            query = query.Where(c => c.Email.ToLower().Contains(filter.Email!.ToLower().Trim()));
        }

        if (filter.RegisteredFrom != null)
        {
            query = query.Where(c => c.RegisteredAt >= filter.RegisteredFrom);
        }

        if (filter.RegisteredTo != null)
        {
            query = query.Where(c => c.RegisteredAt <= filter.RegisteredTo);
        }


        var totalCount = await query.CountAsync();

        var members = await query
        .Skip((filter.Page - 1) * filter.PageSize)
        .Take(filter.PageSize)
        .AsNoTracking()
        .ToListAsync();

        return PageResult<Member>.Ok(members, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<Member?> GetByIdAsync(int id)
    {
        return await context.Members
                        .AsNoTracking()
                        .FirstOrDefaultAsync(member => member.Id == id);
    }

    public async Task<Member> AddAsync(Member member)
    {
        await context.Members.AddAsync(member);
        await context.SaveChangesAsync();
        return member;
    }

    public async Task<int> DeleteAsync(Member member)
    {
        context.Members.Remove(member);
        return await context.SaveChangesAsync();
    }

    public async Task<int> UpdateAsync(Member member)
    {
        context.Members.Update(member);
        return await context.SaveChangesAsync();
    }

    public Task<bool> ExistsByEmailAsync(string email)
    {
        return context.Members.AnyAsync(Member => Member.Email.ToLower() == email.ToLower().Trim());
    }


    public async Task<List<Top3ReaderDto>> GetTopReadersAsync(int count)
    {
        return await context.Borrows
            .Include(b => b.Member)
            .GroupBy(b => new { b.MemberId, b.Member!.FullName })
            .Select(g => new Top3ReaderDto
            {
                MemberId = g.Key.MemberId,
                FullName = g.Key.FullName,
                TotalBorrows = g.Count()
            })
            .OrderByDescending(x => x.TotalBorrows)
            .Take(count)
            .ToListAsync();
    }
}
