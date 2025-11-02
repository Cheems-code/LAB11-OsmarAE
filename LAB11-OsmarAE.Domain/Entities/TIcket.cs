using LAB11_OsmarAE.Domain.Enums;

namespace LAB11_OsmarAE.Domain.Entities;

public class Ticket
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public TicketStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }
    
    private readonly List<Response> _responses = new();
    public IReadOnlyList<Response> Responses => _responses.AsReadOnly();

    private Ticket() { }

    public static Ticket Create(Guid userId, string title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("El título no puede estar vacío.", nameof(title));
        }

        return new Ticket
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = title,
            Description = description,
            Status = TicketStatus.Abierto, 
            CreatedAt = DateTime.UtcNow
        };
    }

    public void CloseTicket()
    {
        if (Status == TicketStatus.Cerrado)
        {
            throw new InvalidOperationException("El ticket ya se encuentra cerrado.");
        }

        Status = TicketStatus.Cerrado;
        ClosedAt = DateTime.UtcNow;
    }
    
    public void SetInProgress()
    {
        if (Status != TicketStatus.Abierto)
        {
            throw new InvalidOperationException("Solo se puede poner en progreso un ticket abierto.");
        }
        Status = TicketStatus.EnProceso;
    }

    public void AddResponse(Response response)
    {
        if (Status == TicketStatus.Cerrado)
        {
            throw new InvalidOperationException("No se pueden añadir respuestas a un ticket cerrado.");
        }
        _responses.Add(response);
    }
}