using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class MentorConfiguration : IEntityTypeConfiguration<Mentor>
{
    public void Configure(EntityTypeBuilder<Mentor> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name)
        .IsRequired()
        .HasMaxLength(100);

        builder.Property(m => m.Email)
        .IsRequired()
        .HasMaxLength(100);

        builder.HasIndex(m => m.Email).IsUnique();

        builder.HasMany(m => m.Courses)
        .WithOne(c => c.Mentor)
        .HasForeignKey(c => c.MentorId);
    }
}
