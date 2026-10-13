namespace AdaptIA.Domain.Entities;

/// <summary>
/// Perfil consolidado (familiar + escolar) do aluno.
/// Relação 1:1 com Student — utilizado na tela de perfil e na geração do prompt para a IA.
/// </summary>
public sealed class StudentProfile
{
    public Guid StudentId { get; private set; } // PK + FK para Student
    public Student Student { get; private set; } = null!;

    // ── Perfil Familiar & Clínico ──────────────────────────────────────────
    public string? Cid { get; private set; }                         // Ex: "F84.0" (nulo caso não seja laudado)
    public string? Interests { get; private set; }                   // Hiperfocos e interesses (ex: Dinossauros, Espaço)
    public string? SensitivitiesAndTriggers { get; private set; }     // Sensibilidades sensoriais e gatilhos de sobrecarga
    public string? ExternalSupport { get; private set; }             // Acompanhamentos externos (Fono, T.O., Psicopedagoga)
    public string? CommunicationPreferences { get; private set; }     // Preferências de comunicação (Verbal, PECS, etc.)
    public string? GuardianName { get; private set; }                // Nome do responsável principal
    public string? GuardianPhone { get; private set; }               // Telefone do responsável
    public string? GuardianEmail { get; private set; }               // E-mail do responsável
    public string? GuardianRelationship { get; private set; }        // Parentesco (Mãe, Pai, Avó, Tutor)

    // ── Perfil Escolar & Pedagógico ────────────────────────────────────────
    public string? ObservedNeurodivergence { get; private set; }     // Neurodivergência observada pelo professor
    public string? AccommodationsNeeded { get; private set; }        // Acomodações necessárias (tempo extra, apoio visual, etc.)
    public string? ReadingWritingLevel { get; private set; }         // Nível de leitura e escrita
    public string? GeneralNotes { get; private set; }                // Observações pedagógicas gerais

    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private StudentProfile() { } // EF Core

    public static StudentProfile Create(
        Guid studentId,
        string? cid = null,
        string? interests = null,
        string? sensitivitiesAndTriggers = null,
        string? externalSupport = null,
        string? communicationPreferences = null,
        string? guardianName = null,
        string? guardianPhone = null,
        string? guardianEmail = null,
        string? guardianRelationship = null,
        string? observedNeurodivergence = null,
        string? accommodationsNeeded = null,
        string? readingWritingLevel = null,
        string? generalNotes = null)
    {
        return new StudentProfile
        {
            StudentId                = studentId,
            Cid                      = cid?.Trim(),
            Interests                = interests?.Trim(),
            SensitivitiesAndTriggers = sensitivitiesAndTriggers?.Trim(),
            ExternalSupport          = externalSupport?.Trim(),
            CommunicationPreferences = communicationPreferences?.Trim(),
            GuardianName             = guardianName?.Trim(),
            GuardianPhone            = guardianPhone?.Trim(),
            GuardianEmail            = guardianEmail?.Trim(),
            GuardianRelationship     = guardianRelationship?.Trim(),
            ObservedNeurodivergence  = observedNeurodivergence?.Trim(),
            AccommodationsNeeded     = accommodationsNeeded?.Trim(),
            ReadingWritingLevel      = readingWritingLevel?.Trim(),
            GeneralNotes             = generalNotes?.Trim(),
            CreatedAt                = DateTime.UtcNow
        };
    }

    public void Update(
        string? cid,
        string? interests,
        string? sensitivitiesAndTriggers,
        string? externalSupport,
        string? communicationPreferences,
        string? guardianName,
        string? guardianPhone,
        string? guardianEmail,
        string? guardianRelationship,
        string? observedNeurodivergence,
        string? accommodationsNeeded,
        string? readingWritingLevel,
        string? generalNotes)
    {
        Cid                      = cid?.Trim();
        Interests                = interests?.Trim();
        SensitivitiesAndTriggers = sensitivitiesAndTriggers?.Trim();
        ExternalSupport          = externalSupport?.Trim();
        CommunicationPreferences = communicationPreferences?.Trim();
        GuardianName             = guardianName?.Trim();
        GuardianPhone            = guardianPhone?.Trim();
        GuardianEmail            = guardianEmail?.Trim();
        GuardianRelationship     = guardianRelationship?.Trim();
        ObservedNeurodivergence  = observedNeurodivergence?.Trim();
        AccommodationsNeeded     = accommodationsNeeded?.Trim();
        ReadingWritingLevel      = readingWritingLevel?.Trim();
        GeneralNotes             = generalNotes?.Trim();
        UpdatedAt                = DateTime.UtcNow;
    }
}
