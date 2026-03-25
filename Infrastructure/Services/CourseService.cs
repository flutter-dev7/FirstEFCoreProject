using System;
using Domain.DTOs.Courses;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class CourseService : ICourseService
{
    private readonly AppDbContext _context;

    public CourseService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<GetCourseDto>> GetAllCoursesAsync()
    {
        var courses = await _context.Courses
        .Select(c => new GetCourseDto
        {
            Id = c.Id,
            Title = c.Title,
            Description = c.Description,
            MentorId = c.MentorId,
            StartDate = c.StartDate,
            EndDate = c.EndDate,
            CreatedAt = c.CreatedAt
        }).ToListAsync();

        return courses;
    }

    public async Task<GetCourseDto?> GetCourseByIdAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);

        if (course == null)
        {
            throw new Exception($"Course with Id = {id} not found");
        }

        return new GetCourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            MentorId = course.MentorId,
            StartDate = course.StartDate,
            EndDate = course.EndDate,
            CreatedAt = course.CreatedAt
        };
    }

    public async Task<bool> CreateCourseAsync(CreateCourseDto request)
    {
        var course = new Course
        {
            Title = request.Title,
            Description = request.Description,
            MentorId = request.MentorId,
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };

        _context.Courses.Add(course);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateCourseAsync(int id, UpdateCourseDto request)
    {
        var course = await _context.Courses.FindAsync(id);

        if (course == null)
        {
            throw new Exception($"Course with Id = {id} not found for update");
        }

        course.Title = request.Title;
        course.Description = request.Description;
        course.MentorId = request.MentorId;
        course.StartDate = request.StartDate;
        course.EndDate = request.EndDate;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteCourseAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);

        if (course == null)
        {
            throw new Exception($"Course with Id = {id} not found for delete");
        }

        _context.Courses.Remove(course);

        await _context.SaveChangesAsync();

        return true;
    }
}
