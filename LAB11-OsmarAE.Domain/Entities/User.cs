namespace LAB11_OsmarAE.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Username { get; private set; }
    public string PasswordHash { get; private set; }
    public string? Email { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private readonly List<Role> _roles = new();
    public IReadOnlyList<Role> Roles => _roles.AsReadOnly();

    private User() { }

    public static User Create(string username, string passwordHash, string? email)
    {
    
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("El nombre de usuario es requerido.", nameof(username));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("El hash de la contraseña es requerido.", nameof(passwordHash));

        return new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            PasswordHash = passwordHash,
            Email = email,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void AssignRole(Role role)
    {
        if (role is null)
            throw new ArgumentNullException(nameof(role));

        if (!_roles.Any(r => r.Id == role.Id))
        {
            _roles.Add(role);
        }
    }
}