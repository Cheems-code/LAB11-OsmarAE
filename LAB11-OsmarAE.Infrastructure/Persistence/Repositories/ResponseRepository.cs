using LAB11_OsmarAE.Domain.Entities;
using LAB11_OsmarAE.Domain.Interfaces;
using LAB11_OsmarAE.Infrastructure.Persistence.DataContext;

namespace LAB11_OsmarAE.Infrastructure.Persistence.Repositories;

public class ResponseRepository : GenericRepository<Response>, IResponseRepository
{
    public ResponseRepository(AppDbContext context) : base(context)
    {
        
    }
}