using Microsoft.EntityFrameworkCore;
using Itsmi.Api.Entities;

namespace Itsmi.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Role> Roles { get; set; } = null!;
    public DbSet<UserRole> UserRoles { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Priority> Priorities { get; set; } = null!;
    public DbSet<IncidentStatus> IncidentStatuses { get; set; } = null!;
    public DbSet<IncidentReopeningRequestStatus> IncidentReopeningRequestStatuses { get; set; } = null!;
    public DbSet<Incident> Incidents { get; set; } = null!;
    public DbSet<IncidentReopeningRequest> IncidentReopeningRequests { get; set; } = null!;
    public DbSet<ActionName> ActionNames { get; set; } = null!;
    public DbSet<IncidentActivity> IncidentActivities { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.Username).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(256);
            entity.Property(e => e.LastName).HasMaxLength(256);
            entity.Property(e => e.Email).HasMaxLength(256);
            //  Ill add max length for PasswordHash once I know the hashing algorithm and its output length

            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()"); 
        });
        modelBuilder.Entity<Role>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.HasData(
                new Role { Id = 1, Label = "Administrator" },
                new Role { Id = 2, Label = "Technician" },
                new Role { Id = 3, Label = "Employee" }
            );
            entity.Property(e => e.Label).HasMaxLength(100);
            entity.HasIndex(e => e.Label).IsUnique();
        });
        modelBuilder.Entity<UserRole>(entity =>
        {
            // Configure composite primary key
            entity.HasKey(ur => new { ur.UserId, ur.RoleId }); 
        });
        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.HasData(
                new Category { Id = 1, Label = "Hardware", Description = "Issues related to hardware components." }, 
                new Category { Id = 2, Label = "Software", Description = "Issues related to software applications." },
                new Category { Id = 3, Label = "Network", Description = "Issues related to network connectivity and performance." },
                new Category { Id = 4, Label = "Access and accounts", Description = "Issues related to user access and account management." },
                new Category { Id = 5, Label = "Email", Description = "Issues related to email services and configurations." },
                new Category { Id = 6, Label = "Printing", Description = "Issues related to printing devices and print jobs." },
                new Category { Id = 7, Label = "Other", Description = "Issues that do not fall under other categories." }
            );
            entity.Property(e => e.Label).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(450);
            entity.HasIndex(e => e.Label).IsUnique();
        });
        modelBuilder.Entity<Priority>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.HasData(
                new Priority { Id = 1, Label = "Low" },
                new Priority { Id = 2, Label = "Medium" },
                new Priority { Id = 3, Label = "High" },
                new Priority { Id = 4, Label = "Critical" }
            );
            entity.Property(e => e.Label).HasMaxLength(100);
            entity.HasIndex(e => e.Label).IsUnique();
        });
        modelBuilder.Entity<IncidentStatus>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.HasData(
                new IncidentStatus { Id = 1, Label = "Pending" },
                new IncidentStatus { Id = 2, Label = "Ongoing" },
                new IncidentStatus { Id = 3, Label = "Done" },
                new IncidentStatus { Id = 4, Label = "Cancelled" }
            );
            entity.Property(e => e.Label).HasMaxLength(100);
            entity.HasIndex(e => e.Label).IsUnique();
        });
        modelBuilder.Entity<IncidentReopeningRequestStatus>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.HasData(
                new IncidentReopeningRequestStatus { Id = 1, Label = "Pending" },
                new IncidentReopeningRequestStatus { Id = 2, Label = "Accepted" },
                new IncidentReopeningRequestStatus { Id = 3, Label = "Rejected" }
            );
            entity.Property(e => e.Label).HasMaxLength(100);
            entity.HasIndex(e => e.Label).IsUnique();
        });
        modelBuilder.HasSequence<int>("TicketReferenceSequence").StartsAt(0).IncrementsBy(1); 
        modelBuilder.Entity<Incident>(entity =>
        {
            entity.Property(e => e.TicketReference).HasDefaultValueSql("CONCAT('TICKET-', YEAR(GETUTCDATE()), '-', FORMAT(NEXT VALUE FOR TicketReferenceSequence, '000000'))");
            entity.Property(e => e.TicketReference).HasMaxLength(100);
            entity.Property(e => e.Title).HasMaxLength(256);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.ResolutionDescription).HasMaxLength(2000);
            entity.HasIndex(e => e.TicketReference).IsUnique();
            entity.Property(e => e.SubmittedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.PriorityId).HasDefaultValue(2); // Default to Medium priority
            entity.Property(e => e.StatusId).HasDefaultValue(1); // Default to Pending status
            entity.HasOne(i => i.Submitter).WithMany().HasForeignKey(i => i.SubmittedBy).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(i => i.Category).WithMany().HasForeignKey(i => i.CategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(i => i.Priority).WithMany().HasForeignKey(i => i.PriorityId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(i => i.Status).WithMany().HasForeignKey(i => i.StatusId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(i => i.Assignee).WithMany().HasForeignKey(i => i.AssignedTo).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<IncidentReopeningRequest>(entity =>
        {
            entity.Property(e => e.Reason).HasMaxLength(2000);
            entity.Property(e => e.RejectionReason).HasMaxLength(2000);
            entity.Property(e => e.RequestedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.StatusId).HasDefaultValue(1); // Default to Pending status
            entity.HasOne(r => r.Incident).WithMany().HasForeignKey(r => r.IncidentId).OnDelete(DeleteBehavior.Restrict); 
            entity.HasOne(r => r.Status).WithMany().HasForeignKey(r => r.StatusId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(r => r.Reviewer).WithMany().HasForeignKey(r => r.ReviewedBy).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(r => r.IncidentId).IsUnique().HasFilter("[status_id] = 1"); // Ensure only one pending request per incident
        });
        modelBuilder.Entity<ActionName>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.HasData(
                new ActionName { Id = 1, Label = "Create" },
                new ActionName { Id = 2, Label = "Assign" },
                new ActionName { Id = 3, Label = "Change Priority" },
                new ActionName { Id = 4, Label = "Change Status" },
                new ActionName { Id = 5, Label = "Change Resolution Deadline" },
                new ActionName { Id = 6, Label = "Cancel" },
                new ActionName { Id = 7, Label = "Archive" },
                new ActionName { Id = 8, Label = "Restore" },
                new ActionName { Id = 9, Label = "Request Reopening" },
                new ActionName { Id = 10, Label = "Accept Reopening" },
                new ActionName { Id = 11, Label = "Reject Reopening" }
            );
            entity.Property(e => e.Label).HasMaxLength(100);
            entity.HasIndex(e => e.Label).IsUnique();
        });
        modelBuilder.Entity<IncidentActivity>(entity =>
        {
            entity.Property(e => e.PreviousResolutionDescription).HasMaxLength(2000);
            entity.Property(e => e.NewResolutionDescription).HasMaxLength(2000);
            entity.Property(e => e.ActionTime).HasDefaultValueSql("SYSUTCDATETIME()");
            entity.HasOne(a => a.Actor).WithMany().HasForeignKey(a => a.ActorId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.ActionName).WithMany().HasForeignKey(a => a.ActionNameId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.Incident).WithMany().HasForeignKey(a => a.IncidentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.PreviousPriority).WithMany().HasForeignKey(a => a.PreviousPriorityId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.NewPriority).WithMany().HasForeignKey(a => a.NewPriorityId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.ReopeningRequest).WithMany().HasForeignKey(a => a.ReopeningRequestId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.PreviousStatus).WithMany().HasForeignKey(a => a.PreviousStatusId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.NewStatus).WithMany().HasForeignKey(a => a.NewStatusId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.PreviousAssignedToUser).WithMany().HasForeignKey(a => a.PreviousAssignedTo).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(a => a.NewAssignedToUser).WithMany().HasForeignKey(a => a.NewAssignedTo).OnDelete(DeleteBehavior.Restrict);
        });

    }
}