using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasKey(std => std.Id);

        builder.Property(std => std.Name)
        .IsRequired()
        .HasMaxLength(100);

        builder.Property(std => std.Email)
        .IsRequired()
        .HasMaxLength(100);

        builder.HasIndex(std => std.Email).IsUnique();

        builder.HasMany(std => std.StudentCourses)
        .WithOne(sc => sc.Student)
        .HasForeignKey(sc => sc.StudentId);
    }
}
