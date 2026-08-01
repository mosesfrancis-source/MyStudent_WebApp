using Microsoft.EntityFrameworkCore;
using StudentsWebApp.Data;
using StudentsWebApp.Models;

namespace StudentsWebApp.Services;

public class CourseService
{
    private readonly StudentsDbContext _context;

    public CourseService(StudentsDbContext context)
    {
        _context = context;
    }

    public async Task<List<Course>> GetAllCoursesAsync()
    {
        return await _context.Courses.AsNoTracking().ToListAsync();
    }

    public async Task AddCourseAsync(Course course)
    {
        _context.Courses.Add(course);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCourseAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course != null)
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Course>> SearchCoursesByNameAsync(string? searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return await GetAllCoursesAsync();
        }

        return await _context.Courses
            .AsNoTracking()
            .Where(c => c.CourseName != null && c.CourseName.Contains(searchTerm))
            .ToListAsync();
    }
}