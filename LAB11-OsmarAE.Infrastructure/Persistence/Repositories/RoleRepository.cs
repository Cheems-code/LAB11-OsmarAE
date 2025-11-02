using LAB11_OsmarAE.Domain.Entities;
using LAB11_OsmarAE.Domain.Interfaces;
using LAB11_OsmarAE.Infrastructure.Persistence.DataContext;

namespace LAB11_OsmarAE.Infrastructure.Persistence.Repositories;

public class RoleRepository : GenericRepository<Role>, IRoleRepository
{
    public RoleRepository(AppDbContext context) : base(context)
    {
    }
}