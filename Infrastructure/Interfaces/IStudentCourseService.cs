using System;
using Domain.DTOs.Courses;
using Domain.DTOs.StudentCourse;

namespace Infrastructure.Interfaces;

public interface IStudentCourseService
{
    Task<IEnumerable<GetStudentCourseDto>> GetAllStudentCourseAsync();
    Task<GetStudentCourseDto?> GetStudentCourseByIdAsync(int studentId, int courseId);
    Task<bool> CreateStudentCourseAsync(CreateStudentCourseDto request);
    Task<bool> UpdateStudentCourseAsync(int studentId, int courseId, UpdateStudentCourseDto request);
    Task<bool> DeleteStudentCourseAsync(int studentId, int courseId);
}
