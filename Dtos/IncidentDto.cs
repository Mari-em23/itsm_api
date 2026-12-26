namespace Itsmi.Api.Dtos;

public class IncidentDto
{
    public int Id { get; set; }
    public string TicketReference { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string SubmitterName { get; set; } = null!;
    public DateTime SubmittedAt { get; set; }
    public string CategoryName { get; set; } = null!;
    public string PriorityName { get; set; } = null!;
    public string? AssigneeName { get; set; }
    public DateTime? ResolutionDeadline { get; set; }
    public string StatusName { get; set; } = null!;
    public string? ResolutionDescription { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime? ArchivedAt { get; set; }
}