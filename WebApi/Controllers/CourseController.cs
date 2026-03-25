using System;
using Domain.DTOs.Courses;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/courses")]
public class CourseController : ControllerBase
{
    private readonly ICourseService _service;

    public CourseController(ICourseService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var courses = await _service.GetAllCoursesAsync();

        return Ok(courses);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var course = await _service.GetCourseByIdAsync(id);

        return Ok(course);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(CreateCourseDto request)
    {
        var res = await _service.CreateCourseAsync(request);

        return Ok(res);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, UpdateCourseDto request)
    {
        var res = await _service.UpdateCourseAsync(id, request);

        return Ok(res);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var res = await _service.DeleteCourseAsync(id);

        return Ok(res);
    }
}
