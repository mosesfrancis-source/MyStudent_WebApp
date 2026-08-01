using System.ComponentModel.DataAnnotations;

namespace StudentsWebApp.Models;

public class Course
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string? CourseName { get; set; }

    [StringLength(20)]
    public string? CourseNumber { get; set; }

    // Navigation property: one course can have many enrollments
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}