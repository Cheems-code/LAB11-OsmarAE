namespace LAB11_OsmarAE.Application.DTOs;

public class ResponseDto
{
    public Guid Id { get; set; }
    public Guid ResponderId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}