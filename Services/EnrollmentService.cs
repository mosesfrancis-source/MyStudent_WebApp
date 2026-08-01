using Microsoft.EntityFrameworkCore;
using StudentsWebApp.Data;
using StudentsWebApp.Models;

namespace StudentsWebApp.Services;

public class EnrollmentService
{
    private readonly StudentsDbContext _context;

    public EnrollmentService(StudentsDbContext context)
    {
        _context = context;
    }

    // Returns enrollments grouped by course number, each group carrying
    // the course details plus its list of enrolled students.
    public async Task<List<IGrouping<string, Enrollment>>> GetEnrollmentsGroupedByCourseAsync()
    {
        var enrollments = await _context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .AsNoTracking()
            .ToListAsync();

        return enrollments
            .GroupBy(e => e.Course?.CourseNumber ?? "Unknown")
            .OrderBy(g => g.Key)
            .ToList();
    }

    public async Task AddEnrollmentAsync(Enrollment enrollment)
    {
        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync();
    }
}