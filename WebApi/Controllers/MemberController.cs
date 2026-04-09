using System;
using Application.DTOs.Book;
using Application.DTOs.Member;
using Application.Interfaces.Services;
using Application.Result;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/members")]
public class MemberController(IMemberService _memberService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetMemberFilterDto filter)
    {
        var members = await _memberService.GetAllAsync(filter);
        return Ok(members);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var member = await _memberService.GetByIdAsync(id);
        if (member is null)
        {
            return NotFound();
        }

        return Ok(member);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMemberDto dto)
    {
        var member = await _memberService.CreateAsync(dto);
        if (member is null)
        {
            return BadRequest();
        }

        return !member.isSuccess ? HandleError(member) : Created("", member);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateMemberDto dto)
    {
        var result = await _memberService.UpdateAsync(id, dto);
        if (result is null)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _memberService.DeleteAsync(id);
        if (result is null)
        {
            return NotFound();
        }

        return NoContent();
    }



    [HttpGet("top-readers")]
    public async Task<IActionResult> GetTopReaders()
    {
        var result = await _memberService.GetTopReadersAsync();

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
