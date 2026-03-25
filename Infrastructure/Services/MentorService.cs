using System;
using Domain.DTOs.Mentors;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class MentorService : IMentorService
{
    private readonly AppDbContext _context;

    public MentorService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<GetMentorDto>> GetAllMentorsAsync()
    {
        var mentors = await _context.Mentors
        .Select(m => new GetMentorDto
        {
            Id = m.Id,
            Name = m.Name,
            Email = m.Email,
            Phone = m.Phone,
            CreatedAt = m.CreatedAt

        }).ToListAsync();

        return mentors;
    }

    public async Task<GetMentorDto?> GetMentorByIdAsync(int id)
    {
        var mentor = await _context.Mentors.FindAsync(id);

        if (mentor == null)
        {
            throw new Exception($"Mentor with Id = {id} not found");
        }

        return new GetMentorDto
        {
            Id = mentor.Id,
            Name = mentor.Name,
            Email = mentor.Email,
            Phone = mentor.Phone,
            CreatedAt = mentor.CreatedAt
        };
    }

    public async Task<bool> CreateMentorAsync(CreateMentorDto request)
    {
        var mentor = new Mentor
        {
            Name = request.Name,
            Email = request.Email,
            Phone = request.Phone
        };

        _context.Mentors.Add(mentor);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateMentorAsync(int id, UpdateMentorDto request)
    {
        var mentor = await _context.Mentors.FindAsync(id);

        if (mentor == null)
        {
            throw new Exception($"Mentor with Id = {id} not found for update");
        }

        mentor.Name = request.Name;
        mentor.Email = request.Email;
        mentor.Phone = request.Phone;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteMentorAsync(int id)
    {
        var mentor = await _context.Mentors.FindAsync(id);

        if (mentor == null)
        {
            throw new Exception($"Mentor with Id = {id} not found for update");
        }

        _context.Remove(mentor);

        await _context.SaveChangesAsync();

        return true;
    }
}
