namespace Itsmi.Api.Dtos;

public class CreateIncidentRequestDto
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int CategoryId { get; set; }
}