namespace LAB11_OsmarAE.Domain.Entities;

public class Response
{
    public Guid Id { get; private set; }
    public Guid TicketId { get; private set; }
    public Guid ResponderId { get; private set; }
    public string Message { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    private Response() { }
    
    public static Response Create(Guid ticketId, Guid responderId, string message)
    {
        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("El mensaje de la respuesta no puede estar vacío.", nameof(message));

        return new Response
        {
            Id = Guid.NewGuid(),
            TicketId = ticketId,
            ResponderId = responderId,
            Message = message,
            CreatedAt = DateTime.UtcNow
        };
    }
}