using System;
using Domain.DTOs.Courses;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ICourseService
{
    Task<IEnumerable<GetCourseDto>> GetAllCoursesAsync();
    Task<GetCourseDto?> GetCourseByIdAsync(int id);
    Task<bool> CreateCourseAsync(CreateCourseDto request);
    Task<bool> UpdateCourseAsync(int id, UpdateCourseDto request);
    Task<bool> DeleteCourseAsync(int id);
}
