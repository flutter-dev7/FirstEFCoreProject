using System;
using Domain.DTOs.Students;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class StudentService : IStudentService
{
    private readonly AppDbContext _context;

    public StudentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<GetStudentDto>> GetAllStudentsAsync()
    {
        var students = await _context.Students
        .Select(s => new GetStudentDto
        {
            Id = s.Id,
            Name = s.Name,
            Email = s.Email,
            Phone = s.Phone,
            CreatedAt = s.CreatedAt
        }).ToListAsync();

        return students;
    }

    public async Task<GetStudentDto?> GetStudentByIdAsync(int id)

    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
        {
            throw new Exception($"Student with Id = {id} not found");
        }

        return new GetStudentDto
        {
            Id = student.Id,
            Name = student.Name,
            Email = student.Email,
            Phone = student.Phone,
            CreatedAt = student.CreatedAt
        };
    }

    public async Task<bool> CreateStudentAsync(CreateStudentDto request)
    {
        var student = new Student
        {
            Name = request.Name,
            Email = request.Email,
            Phone = request.Phone,
            CreatedAt = DateTime.UtcNow
        };

        _context.Students.Add(student);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateStudentAsync(int id, UpdateStudentDto request)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
        {
            throw new Exception($"Student with Id = {id} not found for update");
        }

        student.Name = request.Name;
        student.Email = request.Email;
        student.Phone = request.Phone;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteStudentAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);

        if (student == null)
        {
            throw new Exception($"Student with Id = {id} not found for delete");
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return true;
    }
}
