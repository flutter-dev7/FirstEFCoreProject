using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class StudentCourse
{
    [Required]
    public int StudentId { get; set; }

    [Required]
    public int CourseId { get; set; }
    public bool isCompleted { get; set; }

    // navigation property
    public Student Student { get; set; } = null!;
    public Course Course { get; set; } = null!;
}
