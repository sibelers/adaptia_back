using AdaptIA.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdaptIA.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<School>          Schools          => Set<School>();
    public DbSet<User>            Users            => Set<User>();
    public DbSet<Teacher>         Teachers         => Set<Teacher>();
    public DbSet<TeacherSubject>  TeacherSubjects  => Set<TeacherSubject>();
    public DbSet<TeacherAcademicYear> TeacherAcademicYears => Set<TeacherAcademicYear>();
    public DbSet<Student>         Students         => Set<Student>();
    public DbSet<StudentProfile>  StudentProfiles  => Set<StudentProfile>();
    public DbSet<RefreshToken>    RefreshTokens    => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica todas as configurações IEntityTypeConfiguration<T> do assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
