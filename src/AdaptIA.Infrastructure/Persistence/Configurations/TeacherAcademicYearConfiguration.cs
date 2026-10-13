using AdaptIA.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdaptIA.Infrastructure.Persistence.Configurations;

public sealed class TeacherAcademicYearConfiguration : IEntityTypeConfiguration<TeacherAcademicYear>
{
    public void Configure(EntityTypeBuilder<TeacherAcademicYear> builder)
    {
        builder.ToTable("TeacherAcademicYears");

        builder.HasKey(tay => tay.Id);

        builder.Property(tay => tay.AcademicYear)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(tay => new { tay.TeacherId, tay.AcademicYear })
            .IsUnique();
    }
}
