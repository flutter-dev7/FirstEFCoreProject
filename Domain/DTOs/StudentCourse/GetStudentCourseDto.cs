using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.StudentCourse;

public class GetStudentCourseDto
{
    [Required]
    public int StudentId { get; set; }
    
    [Required]
    public int CourseId { get; set; }
    public bool isCompleted { get; set; } = false;

    // navigation property
    public string StudentName { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
}
