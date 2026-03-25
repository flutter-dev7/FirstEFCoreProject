using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Student
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Phone]
    public string Phone { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // navigation property
    public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
}
