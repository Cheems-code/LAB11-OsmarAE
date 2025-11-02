using LAB11_OsmarAE.Domain.Entities;
using LAB11_OsmarAE.Domain.Interfaces;
using MediatR;

namespace LAB11_OsmarAE.Application.Features.Tickets.Commands;

public class CreateTicketCommand : IRequest<Guid>
{
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, Guid>
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTicketCommandHandler(ITicketRepository ticketRepository, IUnitOfWork unitOfWork)
    {
        _ticketRepository = ticketRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = Ticket.Create(request.UserId, request.Title, request.Description);

        await _ticketRepository.AddAsync(ticket);
        
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ticket.Id;
    }
}