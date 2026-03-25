using System;
using Domain.DTOs.Mentors;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/mentors")]
public class MentorController : ControllerBase
{
    private readonly IMentorService _service;

    public MentorController(IMentorService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var mentors = await _service.GetAllMentorsAsync();

        return Ok(mentors);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var mentor = await _service.GetMentorByIdAsync(id);

        return Ok(mentor);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(CreateMentorDto request)
    {
        var res = await _service.CreateMentorAsync(request);

        return Ok(res);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, UpdateMentorDto request)
    {
        var res = await _service.UpdateMentorAsync(id, request);

        return Ok(res);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var res = await _service.DeleteMentorAsync(id);

        return Ok(res);
    }
}
