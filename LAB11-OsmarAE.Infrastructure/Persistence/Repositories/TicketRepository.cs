using LAB11_OsmarAE.Domain.Entities;
using LAB11_OsmarAE.Domain.Interfaces;
using LAB11_OsmarAE.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;

namespace LAB11_OsmarAE.Infrastructure.Persistence.Repositories;

public class TicketRepository : GenericRepository<Ticket>, ITicketRepository
{
    public TicketRepository(AppDbContext context) : base(context) { }

    public async Task<Ticket?> GetByIdWithResponsesAsync(Guid id)
    {
        return await _context.Tickets
            .Include(t => t.Responses)
            .FirstOrDefaultAsync(t => t.Id == id);
    }
    
    // ... implementación de otros métodos específicos
}