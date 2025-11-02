namespace LAB11_OsmarAE.Application.DTOs;

public class TicketDetailsDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public List<ResponseDto> Responses { get; set; } = new();
}