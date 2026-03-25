using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Title)
        .IsRequired()
        .HasMaxLength(100);

        builder.Property(c => c.MentorId).IsRequired();

        builder.Property(c => c.StartDate).IsRequired();

        builder.Property(c => c.EndDate).IsRequired();

        builder.HasMany(c => c.StudentCourses)
        .WithOne(sc => sc.Course)
        .HasForeignKey(sc => sc.CourseId);
    }

}
