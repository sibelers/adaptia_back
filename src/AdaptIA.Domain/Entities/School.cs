namespace AdaptIA.Domain.Entities;

public sealed class School
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Cnpj { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public ICollection<User> Users { get; private set; } = [];
    public ICollection<Student> Students { get; private set; } = [];

    private School() { } // EF Core

    public static School Create(
        string name,
        string cnpj,
        string address,
        string city,
        string state,
        string? phone = null)
    {
        return new School
        {
            Id        = Guid.NewGuid(),
            Name      = name,
            Cnpj      = cnpj,
            Address   = address,
            City      = city,
            State     = state,
            Phone     = phone,
            IsActive  = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string name, string address, string city, string state, string? phone)
    {
        Name      = name;
        Address   = address;
        City      = city;
        State     = state;
        Phone     = phone;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate() { IsActive = false; UpdatedAt = DateTime.UtcNow; }
    public void Activate()   { IsActive = true;  UpdatedAt = DateTime.UtcNow; }
}
