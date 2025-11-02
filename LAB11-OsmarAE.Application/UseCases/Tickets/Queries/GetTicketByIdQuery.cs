using AutoMapper;
using LAB11_OsmarAE.Application.DTOs; 
using LAB11_OsmarAE.Domain.Interfaces; 
using MediatR;

namespace LAB11_OsmarAE.Application.Features.Tickets.Queries;

public class GetTicketByIdQuery : IRequest<TicketDetailsDto>
{
    public Guid Id { get; set; }
}

public class GetTicketByIdQueryHandler : IRequestHandler<GetTicketByIdQuery, TicketDetailsDto>
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IMapper _mapper;

    public GetTicketByIdQueryHandler(ITicketRepository ticketRepository, IMapper mapper)
    {
        _ticketRepository = ticketRepository;
        _mapper = mapper;
    }


    public async Task<TicketDetailsDto> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
    {
        var ticket = await _ticketRepository.GetByIdAsync(request.Id);

        if (ticket is null)
        {
            throw new Exception($"Ticket con ID {request.Id} no fue encontrado.");
        }

        var ticketDto = _mapper.Map<TicketDetailsDto>(ticket);

        return ticketDto;
    }
}