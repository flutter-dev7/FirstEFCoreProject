using System;
using Domain.DTOs.Mentors;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IMentorService
{
    Task<IEnumerable<GetMentorDto>> GetAllMentorsAsync();
    Task<GetMentorDto?> GetMentorByIdAsync(int id);
    Task<bool> CreateMentorAsync(CreateMentorDto request);
    Task<bool> UpdateMentorAsync(int id, UpdateMentorDto request);
    Task<bool> DeleteMentorAsync(int id);
}
