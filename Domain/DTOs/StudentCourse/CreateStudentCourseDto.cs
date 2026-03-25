using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.DTOs.StudentCourse;

public class CreateStudentCourseDto
{
    [Required]
    public int StudentId { get; set; }

    [Required]
    public int CourseId { get; set; }
}
