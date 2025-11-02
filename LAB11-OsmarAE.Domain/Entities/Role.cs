namespace LAB11_OsmarAE.Domain.Entities;

public class Role
{
    public Guid Id { get; private set; }
    public string RoleName { get; private set; }

    private Role() { }

    public static Role Create(string roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
        {
            throw new ArgumentException("El nombre del rol no puede estar vacío.", nameof(roleName));
        }

        return new Role
        {
            Id = Guid.NewGuid(),
            RoleName = roleName
        };
    }
}