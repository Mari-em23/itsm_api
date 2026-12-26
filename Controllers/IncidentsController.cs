using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // for ToListAsync

using Itsmi.Api.Dtos;
using Itsmi.Api.Entities;
using Itsmi.Api.Data;

namespace Itsmi.Api.Controllers;

[ApiController] // This attribute indicates that the controller responds to web API requests
[Route("api/[controller]")] // The [controller] token in the route template is replaced with the class name minus the "Controller" suffix.
public class IncidentsController : ControllerBase
{
    private readonly AppDbContext context;

    public IncidentsController(AppDbContext context)
    {
        this.context = context;
    }

    [HttpGet(Name = "GetIncidents")] // GET = "/api/incidents"
    public async Task<ActionResult<IEnumerable<IncidentDto>>> GetAll()
    {
        var incidents = await context.Incidents.Select(i => new IncidentDto
        {
            Id  = i.Id,
            TicketReference = i.TicketReference,
            Title = i.Title,
            Description = i.Description,
            SubmitterName = i.Submitter.FirstName + " " + i.Submitter.LastName,
            SubmittedAt = i.SubmittedAt,
            CategoryName = i.Category.Label,
            PriorityName = i.Priority.Label,
            AssigneeName = i.Assignee != null ? i.Assignee.FirstName + " " + i.Assignee.LastName : null,
            ResolutionDeadline = i.ResolutionDeadline,
            StatusName = i.Status.Label,
            ResolutionDescription = i.ResolutionDescription,
            ResolvedAt = i.ResolvedAt,
            ArchivedAt = i.ArchivedAt
        }).ToListAsync();
        return Ok(incidents);
    }

    [HttpGet("{id}", Name = "GetIncidentById")] // GET = "/api/incidents/{id}"
    public async Task<ActionResult<IncidentDto>> GetIncidentById(int id)
    {
        var incident = await context.Incidents.Where(i => i.Id == id).Select(i => new IncidentDto
        {
            Id = i.Id,
            TicketReference = i.TicketReference,
            Title = i.Title,
            Description = i.Description,
            SubmitterName = i.Submitter.FirstName + " " + i.Submitter.LastName,
            SubmittedAt = i.SubmittedAt,
            CategoryName = i.Category.Label,
            PriorityName = i.Priority.Label,
            AssigneeName = i.Assignee != null ? i.Assignee.FirstName + " " + i.Assignee.LastName : null,
            ResolutionDeadline = i.ResolutionDeadline,
            StatusName = i.Status.Label,
            ResolutionDescription = i.ResolutionDescription,
            ResolvedAt = i.ResolvedAt,
            ArchivedAt = i.ArchivedAt
        }).FirstOrDefaultAsync();

        if (incident == null)
        {
            return NotFound();
        }

        return Ok(incident);
    }

    [HttpPost(Name = "AddIncident")] // Post = "/api/incidents"
    public async Task<ActionResult> AddIncident([FromBody] CreateIncidentRequestDto request)
    {
        var submittedBy = 1;
        var incident = new Incident
        {
            Title = request.Title,
            Description = request.Description,
            CategoryId = request.CategoryId,
            SubmittedBy = submittedBy // TODO: replace with authenticated user once auth exists

        };

        context.Incidents.Add(incident);
        await context.SaveChangesAsync();

        var dto = await context.Incidents.Where(i => i.Id == incident.Id).Select(i => new IncidentDto
        {
            Id = i.Id,
            TicketReference = i.TicketReference,
            Title = i.Title,
            Description = i.Description,
            SubmitterName = i.Submitter.FirstName + " " + i.Submitter.LastName,
            SubmittedAt = i.SubmittedAt,
            CategoryName = i.Category.Label,
            PriorityName = i.Priority.Label,
            AssigneeName = i.Assignee != null ? i.Assignee.FirstName + " " + i.Assignee.LastName : null,
            ResolutionDeadline = i.ResolutionDeadline,
            StatusName = i.Status.Label,
            ResolutionDescription = i.ResolutionDescription,
            ResolvedAt = i.ResolvedAt,
            ArchivedAt = i.ArchivedAt

        }).FirstAsync();

        return CreatedAtAction(nameof(GetIncidentById), new { id = incident.Id }, dto);
    }
}
