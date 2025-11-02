using LAB11_OsmarAE.Domain.Interfaces;
using LAB11_OsmarAE.Infrastructure.Persistence.DataContext;

namespace LAB11_OsmarAE.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    
    public IUserRepository UserRepository { get; }
    public ITicketRepository TicketRepository { get; }
    public IRoleRepository RoleRepository { get; }
    public IResponseRepository ResponseRepository { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        
        UserRepository = new UserRepository(_context);
        TicketRepository = new TicketRepository(_context);
        RoleRepository = new RoleRepository(_context);
        ResponseRepository = new ResponseRepository(_context); 
    }

    public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}