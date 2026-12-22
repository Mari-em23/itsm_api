namespace Itsmi.Api.Entities;

public class IncidentReopeningRequest
{
    public int Id { get; set; }
    public int IncidentId { get; set; }
    public Incident Incident { get; set; } = null!;
    public DateTime RequestedAt { get; set; }
    public int StatusId { get; set; }
    public IncidentReopeningRequestStatus Status { get; set; } = null!;
    public string Reason { get; set; } = string.Empty;
    public int? ReviewedBy { get; set; }
    public User? Reviewer { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? RejectionReason { get; set; }
}