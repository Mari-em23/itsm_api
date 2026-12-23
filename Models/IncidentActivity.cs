namespace Itsmi.Api.Entities
{
    public class IncidentActivity
    {
        public int Id { get; set; }
        public int ActorId { get; set; }
        public User Actor { get; set; } = null!;
        public int ActionNameId { get; set; }
        public ActionName ActionName { get; set; } = null!;
        public int IncidentId { get; set; }
        public Incident Incident { get; set; } = null!;
        public DateTime ActionTime { get; set; }
        public int? PreviousPriorityId { get; set; }
        public Priority? PreviousPriority { get; set; }
        public int? NewPriorityId { get; set; }
        public Priority? NewPriority { get; set; }
        public int? ReopeningRequestId { get; set; }
        public IncidentReopeningRequest? ReopeningRequest { get; set; }
        public int? PreviousStatusId { get; set; }
        public IncidentStatus? PreviousStatus { get; set; }
        public int? NewStatusId { get; set; }
        public IncidentStatus? NewStatus { get; set; }
        public int? PreviousAssignedTo { get; set; }
        public User? PreviousAssignedToUser { get; set; }
        public int? NewAssignedTo { get; set; }
        public User? NewAssignedToUser { get; set; }
        public DateTime? PreviousResolutionDeadline { get; set; } 
        public DateTime? NewResolutionDeadline { get; set; }
        public string? PreviousResolutionDescription { get; set; } // These two properties are used when the incident is reopened, to store the previous resolution reason and the new resolution reason.
        public string? NewResolutionDescription { get; set; }

    }
}