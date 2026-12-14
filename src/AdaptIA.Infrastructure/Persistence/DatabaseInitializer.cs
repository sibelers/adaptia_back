using System.Net.Mail;
using AdaptIA.Domain.Entities;
using AdaptIA.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AdaptIA.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider services,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await dbContext.Database.MigrateAsync(cancellationToken);

        await EnsureInitialAdminAsync(
            dbContext,
            configuration.GetSection("InitialAdmin"),
            cancellationToken);

        if (configuration.GetValue<bool>("DevelopmentSeed:Enabled"))
        {
            await SeedDevelopmentDataAsync(dbContext, configuration, cancellationToken);
        }
    }

    private static async Task EnsureInitialAdminAsync(
        AppDbContext dbContext,
        IConfigurationSection adminSection,
        CancellationToken cancellationToken)
    {
        if (!adminSection.GetChildren().Any())
            return;

        var name = adminSection["Name"]?.Trim();
        var email = adminSection["Email"]?.Trim().ToLowerInvariant();
        var cpf = User.CleanCpf(adminSection["Cpf"] ?? string.Empty);
        var password = adminSection["Password"];

        if (string.IsNullOrWhiteSpace(name)
            || string.IsNullOrWhiteSpace(email)
            || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "InitialAdmin requer Name, Email, Cpf e Password configurados.");
        }

        if (name.Length > 200
            || email.Length > 256
            || !MailAddress.TryCreate(email, out _)
            || cpf.Length != 11
            || password.Length < 12)
        {
            throw new InvalidOperationException(
                "InitialAdmin contém dados inválidos; informe nome, e-mail válido, CPF com 11 dígitos e senha com ao menos 12 caracteres.");
        }

        var existingUser = await dbContext.Users
            .SingleOrDefaultAsync(user => user.Email == email, cancellationToken);

        if (existingUser is not null)
        {
            if (existingUser.Role != UserRole.SystemAdmin)
            {
                throw new InvalidOperationException(
                    $"O e-mail configurado em InitialAdmin já pertence a um usuário que não é SystemAdmin: '{email}'.");
            }

            return;
        }

        var cpfInUse = await dbContext.Users
            .AnyAsync(user => user.Cpf == cpf, cancellationToken);

        if (cpfInUse)
        {
            throw new InvalidOperationException(
                "O CPF configurado em InitialAdmin já pertence a outro usuário.");
        }

        dbContext.Users.Add(User.Create(
            name,
            email,
            cpf,
            BCrypt.Net.BCrypt.HashPassword(password),
            UserRole.SystemAdmin));

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedDevelopmentDataAsync(
        AppDbContext dbContext,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        const string schoolName = "Escola Municipal Horizonte";
        const string schoolCnpj = "12.345.678/0001-90";
        const string teacherName = "Professora Exemplo";
        const string teacherEmail = "professor.dev@adaptia.local";
        const string teacherCpf = "22233344405";

        var teacherPassword = configuration["DevelopmentSeed:Teacher:Password"];
        if (string.IsNullOrWhiteSpace(teacherPassword) || teacherPassword.Length < 12)
        {
            throw new InvalidOperationException(
                "DevelopmentSeed:Teacher:Password deve estar configurado com ao menos 12 caracteres.");
        }

        var school = await dbContext.Schools
            .SingleOrDefaultAsync(item => item.Cnpj == schoolCnpj, cancellationToken);

        if (school is null)
        {
            school = School.Create(
                schoolName,
                schoolCnpj,
                "Rua das Palmeiras, 100",
                "Campinas",
                "SP",
                "(19) 3000-0000");
            dbContext.Schools.Add(school);
        }
        else if (school.Name != schoolName)
        {
            throw new InvalidOperationException(
                $"O CNPJ reservado para a escola de demonstração já está associado a outra escola: '{schoolCnpj}'.");
        }

        var teacherUser = await dbContext.Users
            .SingleOrDefaultAsync(user => user.Email == teacherEmail, cancellationToken);

        if (teacherUser is null)
        {
            var cpfInUse = await dbContext.Users
                .AnyAsync(user => user.Cpf == teacherCpf, cancellationToken);

            if (cpfInUse)
            {
                throw new InvalidOperationException(
                    "O CPF reservado para o professor de demonstração já pertence a outro usuário.");
            }

            teacherUser = User.Create(
                teacherName,
                teacherEmail,
                teacherCpf,
                BCrypt.Net.BCrypt.HashPassword(teacherPassword),
                UserRole.Teacher,
                school.Id);
            dbContext.Users.Add(teacherUser);
        }
        else if (teacherUser.Role != UserRole.Teacher || teacherUser.SchoolId != school.Id)
        {
            throw new InvalidOperationException(
                $"O e-mail reservado para o professor de demonstração já pertence a um usuário incompatível: '{teacherEmail}'.");
        }

        var teacher = await dbContext.Teachers
            .SingleOrDefaultAsync(item => item.UserId == teacherUser.Id, cancellationToken);

        if (teacher is null)
        {
            teacher = Teacher.Create(teacherUser.Id, [], []);
            dbContext.Teachers.Add(teacher);
        }

        foreach (var subject in new[] { "Matemática", "Ciências" })
        {
            var subjectExists = await dbContext.TeacherSubjects
                .AnyAsync(
                    item => item.TeacherId == teacher.UserId && item.SubjectName == subject,
                    cancellationToken);

            if (!subjectExists)
                dbContext.TeacherSubjects.Add(TeacherSubject.Create(teacher.UserId, subject));
        }

        foreach (var academicYear in new[] { "5º Ano", "6º Ano", "7º Ano" })
        {
            var academicYearExists = await dbContext.TeacherAcademicYears
                .AnyAsync(
                    item => item.TeacherId == teacher.UserId && item.AcademicYear == academicYear,
                    cancellationToken);

            if (!academicYearExists)
            {
                dbContext.TeacherAcademicYears.Add(
                    TeacherAcademicYear.Create(teacher.UserId, academicYear));
            }
        }

        var students = new[]
        {
            new
            {
                Name = "Ana Clara Souza",
                AcademicYear = "5º Ano",
                BirthDate = new DateOnly(2015, 3, 14),
                Interests = "Desenho, animais e astronomia",
                Accommodations = "Instruções curtas e apoio visual nas atividades.",
                ReadingLevel = "Em desenvolvimento; lê textos curtos com autonomia."
            },
            new
            {
                Name = "Bruno Martins Lima",
                AcademicYear = "6º Ano",
                BirthDate = new DateOnly(2014, 8, 22),
                Interests = "Futebol, experiências científicas e jogos de lógica",
                Accommodations = "Dividir tarefas longas em etapas e confirmar a compreensão.",
                ReadingLevel = "Lê textos adequados ao ano escolar e identifica ideias principais."
            },
            new
            {
                Name = "Caio Ferreira Alves",
                AcademicYear = "7º Ano",
                BirthDate = new DateOnly(2013, 11, 5),
                Interests = "Robótica, música e histórias em quadrinhos",
                Accommodations = "Oferecer tempo adicional em atividades com várias instruções.",
                ReadingLevel = "Boa compreensão de textos; está desenvolvendo a produção escrita."
            }
        };

        for (var index = 0; index < students.Length; index++)
        {
            var studentSeed = students[index];
            var student = await dbContext.Students
                .SingleOrDefaultAsync(
                    item => item.SchoolId == school.Id && item.Name == studentSeed.Name,
                    cancellationToken);

            if (student is null)
            {
                student = Student.Create(
                    studentSeed.Name,
                    school.Id,
                    studentSeed.AcademicYear,
                    studentSeed.BirthDate);
                dbContext.Students.Add(student);
            }
            else if (student.AcademicYear != studentSeed.AcademicYear
                     || student.BirthDate != studentSeed.BirthDate)
            {
                throw new InvalidOperationException(
                    $"O aluno reservado para demonstração já existe com dados diferentes: '{studentSeed.Name}'.");
            }

            var profileExists = await dbContext.StudentProfiles
                .AnyAsync(profile => profile.StudentId == student.Id, cancellationToken);

            if (!profileExists)
            {
                dbContext.StudentProfiles.Add(StudentProfile.Create(
                    student.Id,
                    interests: studentSeed.Interests,
                    sensitivitiesAndTriggers: "Prefere ambientes organizados e com pouco ruído.",
                    externalSupport: "Acompanhamento pedagógico escolar.",
                    communicationPreferences: "Instruções verbais acompanhadas de exemplos visuais.",
                    guardianName: $"Responsável {index + 1}",
                    guardianPhone: $"1190000000{index + 1}",
                    guardianEmail: $"responsavel{index + 1}@example.invalid",
                    guardianRelationship: "Responsável",
                    accommodationsNeeded: studentSeed.Accommodations,
                    readingWritingLevel: studentSeed.ReadingLevel,
                    generalNotes: "Dados fictícios para testes de desenvolvimento."));
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
