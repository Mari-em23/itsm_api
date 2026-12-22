using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Itsmi.Api.Migrations;

/// <inheritdoc />
public partial class _20261222101605_AddReopeningRequests : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "incident_reopening_requests",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                incident_id = table.Column<int>(type: "int", nullable: false),
                requested_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                status_id = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                reason = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                reviewed_by = table.Column<int>(type: "int", nullable: true),
                reviewed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                rejection_reason = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_incident_reopening_requests", x => x.id);
                table.ForeignKey(
                    name: "fk_incident_reopening_requests_incident_reopening_request_statuses_status_id",
                    column: x => x.status_id,
                    principalTable: "incident_reopening_request_statuses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_incident_reopening_requests_incidents_incident_id",
                    column: x => x.incident_id,
                    principalTable: "incidents",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_incident_reopening_requests_users_reviewed_by",
                    column: x => x.reviewed_by,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_incident_reopening_requests_incident_id",
            table: "incident_reopening_requests",
            column: "incident_id",
            unique: true,
            filter: "[status_id] = 1");

        migrationBuilder.CreateIndex(
            name: "ix_incident_reopening_requests_reviewed_by",
            table: "incident_reopening_requests",
            column: "reviewed_by");

        migrationBuilder.CreateIndex(
            name: "ix_incident_reopening_requests_status_id",
            table: "incident_reopening_requests",
            column: "status_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "incident_reopening_requests");
    }
}
