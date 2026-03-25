using System;
using Domain.DTOs.Students;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IStudentService
{
    Task<IEnumerable<GetStudentDto>> GetAllStudentsAsync();
    Task<GetStudentDto?> GetStudentByIdAsync(int id);
    Task<bool> CreateStudentAsync(CreateStudentDto request);
    Task<bool> UpdateStudentAsync(int id, UpdateStudentDto request);
    Task<bool> DeleteStudentAsync(int id);
}
