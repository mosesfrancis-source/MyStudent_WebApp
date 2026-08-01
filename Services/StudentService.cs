using Microsoft.EntityFrameworkCore;
using StudentsWebApp.Data;
using StudentsWebApp.Models;

namespace StudentsWebApp.Services;

public class StudentService
{
    private readonly StudentsDbContext _context;

    public StudentService(StudentsDbContext context)
    {
        _context = context;
    }

    public async Task<List<Student>> GetAllStudentsAsync()
    {
        return await _context.Students.AsNoTracking().ToListAsync();
    }

    public async Task<Student?> GetStudentByIdAsync(int id)
    {
        return await _context.Students.FindAsync(id);
    }

    public async Task AddStudentAsync(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateStudentAsync(Student student)
    {
        _context.Students.Update(student);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteStudentAsync(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student != null)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
    }

    // Supports search by numeric Id OR partial LastName match
    public async Task<List<Student>> SearchStudentsAsync(string? searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return await GetAllStudentsAsync();
        }

        if (int.TryParse(searchTerm, out int id))
        {
            return await _context.Students
                .AsNoTracking()
                .Where(s => s.Id == id)
                .ToListAsync();
        }

        return await _context.Students
            .AsNoTracking()
            .Where(s => s.LastName != null && s.LastName.Contains(searchTerm))
            .ToListAsync();
    }
}