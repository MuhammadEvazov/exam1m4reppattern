using System;
using Application.DTOs.Book;
using Application.DTOs.Member;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Result;
using Domain;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class MemberService : IMemberService
{

    private readonly IMemberRepository _memberRepository;
    private readonly ILogger<MemberService> _logger;

    public MemberService(ILogger<MemberService> logger, IMemberRepository memberRepository)
    {
        _logger = logger;
        _memberRepository = memberRepository;
    }
    public async Task<Result<CreateMemberResponseDto>> CreateAsync(CreateMemberDto dto)
    {
        if(string.IsNullOrWhiteSpace(dto.FullName))
        {
            return Result<CreateMemberResponseDto>.Fail("Full Name is required", ErrorType.Validation);
        }

        if(string.IsNullOrWhiteSpace(dto.Email))
        {
            return Result<CreateMemberResponseDto>.Fail("Email is required", ErrorType.Validation);
        }

        if(dto.Email.Contains("@") == false || dto.Email.Contains(".") == false)
        {
            return Result<CreateMemberResponseDto>.Fail("Email is not valid", ErrorType.Validation);
        }

         var exists = await _memberRepository.ExistsByEmailAsync(dto.Email);
        if(exists)        {
            return Result<CreateMemberResponseDto>.Fail("Member with the same email already exists", ErrorType.Conflict);}


        _logger.LogInformation("Creating Member with FullName: {FullName}", dto.FullName);
        var newMember = new Member
        {
            FullName = dto.FullName,
            Email = dto.Email,
            RegisteredAt = DateTime.UtcNow
        };

        await _memberRepository.AddAsync(newMember);

        _logger.LogInformation("Member created with ID: {Id}", newMember.Id);

        return Result<CreateMemberResponseDto>.Ok(new CreateMemberResponseDto
        {
            Id = newMember.Id,
            FullName = newMember.FullName,
            Email = newMember.Email,
        });
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        _logger.LogInformation("Deleting Member with ID: {Id}", id);
        var entity = await _memberRepository.GetByIdAsync(id);
        if (entity == null)
        {
            _logger.LogWarning("Member with ID: {Id} not found for deletion", id);
            return Result<bool>.Fail("Member not found", ErrorType.NotFound);
        }

        await _memberRepository.DeleteAsync(entity);

        _logger.LogInformation("Member with ID: {Id} deleted successfully", id);

        return Result<bool>.Ok(true);
    }

    public async Task<Result<List<GetMemberDto>>> GetAllAsync(GetMemberFilterDto filter)
    {
        _logger.LogInformation("Retrieving categories with filter: {@Filter}", filter);
        var Member = await _memberRepository.GetAllAsync(filter);

        var dto = Member.Items.Select(c => new GetMemberDto
        {
            Id = c.Id,
            FullName = c.FullName,
            Email = c.Email,
            RegisteredAt = c.RegisteredAt
        }).ToList();

        return Result<List<GetMemberDto>>.Ok(dto);

    }

    public async Task<Result<GetMemberDto?>> GetByIdAsync(int id)
    {
        _logger.LogInformation("Retrieving Member with ID: {Id}", id);
        var Member = await _memberRepository.GetByIdAsync(id);
        if (Member == null)
        {
            _logger.LogWarning("Member with ID: {Id} not found", id);
            return Result<GetMemberDto?>.Fail("Member not found", ErrorType.NotFound);
        }

        var dto = new GetMemberDto
        {
            Id = Member.Id,
            FullName = Member.FullName,
            Email = Member.Email,
            RegisteredAt = Member.RegisteredAt
        };

        return Result<GetMemberDto?>.Ok(dto);
    }


    public async Task<Result<int>> UpdateAsync(int id, UpdateMemberDto dto)
    {
        
        _logger.LogInformation("Updating Member with ID: {Id}", id);
        var Member = await _memberRepository.GetByIdAsync(id);

        if (Member == null)
        {
            _logger.LogWarning("Member with ID: {Id} not found for update", id);
            return Result<int>.Fail("Member not found", ErrorType.NotFound);
        }

       if(string.IsNullOrWhiteSpace(dto.FullName))
        {
            return Result<int>.Fail("Full Name is required", ErrorType.Validation);
        }

        if(string.IsNullOrWhiteSpace(dto.Email))
        {
            return Result<int>.Fail("Email is required", ErrorType.Validation);
        }

        if(dto.Email.Contains("@") == false || dto.Email.Contains(".") == false)
        {
            return Result<int>.Fail("Email is not valid", ErrorType.Validation);
        }

        var exists = await _memberRepository.ExistsByEmailAsync(dto.Email);
        if (exists && Member.Email != dto.Email)
        {
            return Result<int>.Fail("Email is already in use", ErrorType.Validation);
        }

        var result = await _memberRepository.UpdateAsync(Member);
        if (result == 0)
        {
            _logger.LogWarning("No changes were made to Member with ID: {Id}", id);
            return Result<int>.Fail("No changes were made", ErrorType.NoChange);
        }

        _logger.LogInformation("Member with ID: {Id} updated successfully", id);
        return Result<int>.Ok(result);
    }


     public async Task<Result<List<Top3ReaderDto>>> GetTopReadersAsync()
    {
        _logger.LogInformation("Getting top readers");

        var result = await _memberRepository.GetTopReadersAsync(3);

        return Result<List<Top3ReaderDto>>.Ok(result);
    }
}
