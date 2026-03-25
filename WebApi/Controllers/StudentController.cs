using System;
using System.Security.Cryptography.X509Certificates;
using Domain.DTOs.Students;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/students")]
public class StudentController : ControllerBase
{
    private readonly IStudentService _service;
    
    public StudentController(IStudentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var students = await _service.GetAllStudentsAsync();

        return Ok(students);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var student = await _service.GetStudentByIdAsync(id);

        return Ok(student);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(CreateStudentDto request)
    {
        var res = await _service.CreateStudentAsync(request);

        return Ok(res);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, UpdateStudentDto request)
    {
        var res = await _service.UpdateStudentAsync(id, request);

        return Ok(res);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var res = await _service.DeleteStudentAsync(id);

        return Ok(res);
    }
}
