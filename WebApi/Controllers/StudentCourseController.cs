using System;
using Domain.DTOs.StudentCourse;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/studentcourse")]
public class StudentCourseController : ControllerBase
{
    private readonly IStudentCourseService _service;

    public StudentCourseController(IStudentCourseService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var studentCourse = await _service.GetAllStudentCourseAsync();

        return Ok(studentCourse);
    }

    [HttpGet("student/{studentId:int}/course/{courseId:int}")]
    public async Task<IActionResult> GetByIdAsync(int studentId, int courseId)
    {
        var studentCourse = await _service.GetStudentCourseByIdAsync(studentId, courseId);

        return Ok(studentCourse);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(CreateStudentCourseDto request)
    {
        var res = await _service.CreateStudentCourseAsync(request);

        return Ok(res);
    }

    [HttpPut("student/{studentId:int}/course/{courseId:int}")]
    public async Task<IActionResult> UpdateAsync(int studentId, int courseId, UpdateStudentCourseDto request)
    {
        var res = await _service.UpdateStudentCourseAsync(studentId, courseId, request);

        return Ok(res);
    }

    [HttpDelete("student/{studentId:int}/course/{courseId:int}")]
    public async Task<IActionResult> DeleteAsync(int studentId, int courseId)
    {
        var res = await _service.DeleteStudentCourseAsync(studentId, courseId);

        return Ok(res);
    }

}
