using System;
using Domain.DTOs.StudentCourse;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class StudentCourseService : IStudentCourseService
{
    private readonly AppDbContext _context;

    public StudentCourseService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<GetStudentCourseDto>> GetAllStudentCourseAsync()
    {
        var studentCourse = await _context.StudentCourses
        .Select(sc => new GetStudentCourseDto
        {
            StudentId = sc.StudentId,
            CourseId = sc.CourseId,
            isCompleted = sc.isCompleted,
            StudentName = sc.Student.Name,
            CourseTitle = sc.Course.Title
        }).ToListAsync();

        return studentCourse;
    }

    public async Task<GetStudentCourseDto?> GetStudentCourseByIdAsync(int studentId, int courseId)
    {
        var studentCourse = await _context.StudentCourses
        .Include(sc => sc.Student)
        .Include(sc => sc.Course)
        .FirstOrDefaultAsync(sc => sc.StudentId == studentId && sc.CourseId == courseId);

        if (studentCourse == null)
        {
            throw new Exception($"Student with studentId = {studentId} and Course with courseId = {courseId} not found");
        }

        return new GetStudentCourseDto
        {
            StudentId = studentCourse.StudentId,
            CourseId = studentCourse.CourseId,
            isCompleted = studentCourse.isCompleted,
            StudentName = studentCourse.Student.Name,
            CourseTitle = studentCourse.Course.Title
        };
    }

    public async Task<bool> CreateStudentCourseAsync(CreateStudentCourseDto request)
    {
        var exists = await _context.StudentCourses
        .AnyAsync(sc => sc.StudentId == request.StudentId && sc.CourseId == request.CourseId);

        if (exists)
        {
            throw new Exception("This student is already enrolled in this course");
        }

        var studentCourse = new StudentCourse
        {
            StudentId = request.StudentId,
            CourseId = request.CourseId
        };

        _context.StudentCourses.Add(studentCourse);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateStudentCourseAsync(int studentId, int courseId, UpdateStudentCourseDto request)
    {
        var studentCourse = await _context.StudentCourses
        .Include(sc => sc.Student)
        .Include(sc => sc.Course)
        .FirstOrDefaultAsync(sc => sc.StudentId == studentId && sc.CourseId == courseId);

        if (studentCourse == null)
        {
            throw new Exception($"Student with studentId = {studentId} and Course with courseId = {courseId} not found for update");
        }

        studentCourse.StudentId = studentId;
        studentCourse.CourseId = courseId;
        studentCourse.isCompleted = request.isCompleted;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteStudentCourseAsync(int studentId, int courseId)
    {
        var studentCourse = await _context.StudentCourses
                .Include(sc => sc.Student)
                .Include(sc => sc.Course)
                .FirstOrDefaultAsync(sc => sc.StudentId == studentId && sc.CourseId == courseId);
        if (studentCourse == null)
        {
            throw new Exception($"Student with studentId = {studentId} and Course with courseId = {courseId} not found for update");
        }

        _context.StudentCourses.Remove(studentCourse);

        await _context.SaveChangesAsync();

        return true;
    }
}
