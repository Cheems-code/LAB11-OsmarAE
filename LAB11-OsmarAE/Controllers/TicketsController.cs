using LAB11_OsmarAE.Application.DTOs;
using LAB11_OsmarAE.Application.Features.Tickets.Commands;
using LAB11_OsmarAE.Application.Features.Tickets.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LAB11_OsmarAE.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ISender _mediator;

    public TicketsController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTicket([FromBody] CreateTicketCommand command)
    {
        var ticketId = await _mediator.Send(command);

        return CreatedAtAction(nameof(GetTicketById), new { id = ticketId }, null);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TicketDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTicketById(Guid id)
    {
        var query = new GetTicketByIdQuery { Id = id };
        var ticket = await _mediator.Send(query);
        
        return Ok(ticket);
    }
}