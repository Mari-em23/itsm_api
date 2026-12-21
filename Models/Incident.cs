namespace Itsmi.Api.Entities;

public class Incident
{
    public int Id { get; set; }
    public string TicketReference { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int SubmittedBy { get; set; }
    public User Submitter { get; set; } = null!;
    public DateTime SubmittedAt { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public int PriorityId { get; set; }
    public Priority Priority { get; set; } = null!;
    public int? AssignedTo { get; set; }
    public User? Assignee { get; set; }
    public DateTime? ResolutionDeadline { get; set; }
    public int StatusId { get; set; }
    public IncidentStatus Status { get; set; } = null!;
    public string? ResolutionDescription { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime? ArchivedAt { get; set; }
}