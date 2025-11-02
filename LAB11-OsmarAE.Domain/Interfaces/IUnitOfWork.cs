namespace LAB11_OsmarAE.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository UserRepository { get; }
    ITicketRepository TicketRepository { get; }
    IRoleRepository RoleRepository { get; }
    IResponseRepository ResponseRepository { get; }

    Task<int> CompleteAsync(CancellationToken cancellationToken = default);
}