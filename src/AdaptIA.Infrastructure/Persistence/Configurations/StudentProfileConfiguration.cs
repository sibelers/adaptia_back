using AdaptIA.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AdaptIA.Infrastructure.Persistence.Configurations;

public sealed class StudentProfileConfiguration : IEntityTypeConfiguration<StudentProfile>
{
    public void Configure(EntityTypeBuilder<StudentProfile> builder)
    {
        builder.ToTable("StudentProfiles");

        builder.HasKey(sp => sp.StudentId);

        // ── Perfil Familiar & Clínico ──────────────────────────────────────────
        builder.Property(sp => sp.Cid)
            .HasMaxLength(20);

        builder.Property(sp => sp.Interests)
            .HasMaxLength(1000);

        builder.Property(sp => sp.SensitivitiesAndTriggers)
            .HasMaxLength(1000);

        builder.Property(sp => sp.ExternalSupport)
            .HasMaxLength(500);

        builder.Property(sp => sp.CommunicationPreferences)
            .HasMaxLength(500);

        builder.Property(sp => sp.GuardianName)
            .HasMaxLength(200);

        builder.Property(sp => sp.GuardianPhone)
            .HasMaxLength(30);

        builder.Property(sp => sp.GuardianEmail)
            .HasMaxLength(256);

        builder.Property(sp => sp.GuardianRelationship)
            .HasMaxLength(100);

        // ── Perfil Escolar & Pedagógico ────────────────────────────────────────
        builder.Property(sp => sp.ObservedNeurodivergence)
            .HasMaxLength(500);

        builder.Property(sp => sp.AccommodationsNeeded)
            .HasMaxLength(2000);

        builder.Property(sp => sp.ReadingWritingLevel)
            .HasMaxLength(500);

        builder.Property(sp => sp.GeneralNotes)
            .HasMaxLength(2000);

        builder.Property(sp => sp.CreatedAt)
            .IsRequired();

        builder.Property(sp => sp.UpdatedAt);
    }
}
