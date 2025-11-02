using LAB11_OsmarAE.Domain.Entities;
using LAB11_OsmarAE.Domain.Interfaces;
using LAB11_OsmarAE.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;

namespace LAB11_OsmarAE.Infrastructure.Persistence.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<User?> GetUserWithRolesAsync(Guid id)
    {
        return await _context.Users
            .Include(u => u.Roles) 
            .FirstOrDefaultAsync(u => u.Id == id);
    }
}