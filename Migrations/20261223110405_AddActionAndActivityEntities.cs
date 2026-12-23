using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Itsmi.Api.Migrations;

/// <inheritdoc />
public partial class _20261223110405_AddActionAndActivityEntities : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "action_names",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false),
                label = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_action_names", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "incident_activities",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                actor_id = table.Column<int>(type: "int", nullable: false),
                action_name_id = table.Column<int>(type: "int", nullable: false),
                incident_id = table.Column<int>(type: "int", nullable: false),
                action_time = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                previous_priority_id = table.Column<int>(type: "int", nullable: true),
                new_priority_id = table.Column<int>(type: "int", nullable: true),
                reopening_request_id = table.Column<int>(type: "int", nullable: true),
                previous_status_id = table.Column<int>(type: "int", nullable: true),
                new_status_id = table.Column<int>(type: "int", nullable: true),
                previous_assigned_to = table.Column<int>(type: "int", nullable: true),
                new_assigned_to = table.Column<int>(type: "int", nullable: true),
                previous_resolution_deadline = table.Column<DateTime>(type: "datetime2", nullable: true),
                new_resolution_deadline = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_incident_activities", x => x.id);
                table.ForeignKey(
                    name: "fk_incident_activities_action_names_action_name_id",
                    column: x => x.action_name_id,
                    principalTable: "action_names",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_incident_activities_incident_reopening_requests_reopening_request_id",
                    column: x => x.reopening_request_id,
                    principalTable: "incident_reopening_requests",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_incident_activities_incident_statuses_new_status_id",
                    column: x => x.new_status_id,
                    principalTable: "incident_statuses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_incident_activities_incident_statuses_previous_status_id",
                    column: x => x.previous_status_id,
                    principalTable: "incident_statuses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_incident_activities_incidents_incident_id",
                    column: x => x.incident_id,
                    principalTable: "incidents",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_incident_activities_priorities_new_priority_id",
                    column: x => x.new_priority_id,
                    principalTable: "priorities",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_incident_activities_priorities_previous_priority_id",
                    column: x => x.previous_priority_id,
                    principalTable: "priorities",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_incident_activities_users_actor_id",
                    column: x => x.actor_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_incident_activities_users_new_assigned_to",
                    column: x => x.new_assigned_to,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_incident_activities_users_previous_assigned_to",
                    column: x => x.previous_assigned_to,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "action_names",
            columns: new[] { "id", "label" },
            values: new object[,]
            {
                { 1, "Create" },
                { 2, "Assign" },
                { 3, "Change Priority" },
                { 4, "Change Status" },
                { 5, "Change Resolution Deadline" },
                { 6, "Cancel" },
                { 7, "Archive" },
                { 8, "Restore" },
                { 9, "Request Reopening" },
                { 10, "Accept Reopening" },
                { 11, "Reject Reopening" }
            });

        migrationBuilder.CreateIndex(
            name: "ix_action_names_label",
            table: "action_names",
            column: "label",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_incident_activities_action_name_id",
            table: "incident_activities",
            column: "action_name_id");

        migrationBuilder.CreateIndex(
            name: "ix_incident_activities_actor_id",
            table: "incident_activities",
            column: "actor_id");

        migrationBuilder.CreateIndex(
            name: "ix_incident_activities_incident_id",
            table: "incident_activities",
            column: "incident_id");

        migrationBuilder.CreateIndex(
            name: "ix_incident_activities_new_assigned_to",
            table: "incident_activities",
            column: "new_assigned_to");

        migrationBuilder.CreateIndex(
            name: "ix_incident_activities_new_priority_id",
            table: "incident_activities",
            column: "new_priority_id");

        migrationBuilder.CreateIndex(
            name: "ix_incident_activities_new_status_id",
            table: "incident_activities",
            column: "new_status_id");

        migrationBuilder.CreateIndex(
            name: "ix_incident_activities_previous_assigned_to",
            table: "incident_activities",
            column: "previous_assigned_to");

        migrationBuilder.CreateIndex(
            name: "ix_incident_activities_previous_priority_id",
            table: "incident_activities",
            column: "previous_priority_id");

        migrationBuilder.CreateIndex(
            name: "ix_incident_activities_previous_status_id",
            table: "incident_activities",
            column: "previous_status_id");

        migrationBuilder.CreateIndex(
            name: "ix_incident_activities_reopening_request_id",
            table: "incident_activities",
            column: "reopening_request_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "incident_activities");

        migrationBuilder.DropTable(
            name: "action_names");
    }
}
