using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Itsmi.Api.Migrations;

/// <inheritdoc />
public partial class _20261221192705_AddIncidents : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<bool>(
            name: "is_active",
            table: "users",
            type: "bit",
            nullable: false,
            defaultValue: true,
            oldClrType: typeof(bool),
            oldType: "bit");

        migrationBuilder.AlterColumn<DateTime>(
            name: "created_at",
            table: "users",
            type: "datetime2",
            nullable: false,
            defaultValueSql: "SYSUTCDATETIME()",
            oldClrType: typeof(DateTime),
            oldType: "datetime2");

        migrationBuilder.CreateTable(
            name: "incidents",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ticket_reference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                title = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                submitted_by = table.Column<int>(type: "int", nullable: false),
                submitted_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                category_id = table.Column<int>(type: "int", nullable: false),
                priority_id = table.Column<int>(type: "int", nullable: false, defaultValue: 2),
                assigned_to = table.Column<int>(type: "int", nullable: true),
                resolution_deadline = table.Column<DateTime>(type: "datetime2", nullable: true),
                status_id = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                resolution_description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                resolved_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                archived_at = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_incidents", x => x.id);
                table.ForeignKey(
                    name: "fk_incidents_categories_category_id",
                    column: x => x.category_id,
                    principalTable: "categories",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_incidents_incident_statuses_status_id",
                    column: x => x.status_id,
                    principalTable: "incident_statuses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_incidents_priorities_priority_id",
                    column: x => x.priority_id,
                    principalTable: "priorities",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_incidents_users_assigned_to",
                    column: x => x.assigned_to,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_incidents_users_submitted_by",
                    column: x => x.submitted_by,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_incidents_assigned_to",
            table: "incidents",
            column: "assigned_to");

        migrationBuilder.CreateIndex(
            name: "ix_incidents_category_id",
            table: "incidents",
            column: "category_id");

        migrationBuilder.CreateIndex(
            name: "ix_incidents_priority_id",
            table: "incidents",
            column: "priority_id");

        migrationBuilder.CreateIndex(
            name: "ix_incidents_status_id",
            table: "incidents",
            column: "status_id");

        migrationBuilder.CreateIndex(
            name: "ix_incidents_submitted_by",
            table: "incidents",
            column: "submitted_by");

        migrationBuilder.CreateIndex(
            name: "ix_incidents_ticket_reference",
            table: "incidents",
            column: "ticket_reference",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "incidents");

        migrationBuilder.AlterColumn<bool>(
            name: "is_active",
            table: "users",
            type: "bit",
            nullable: false,
            oldClrType: typeof(bool),
            oldType: "bit",
            oldDefaultValue: true);

        migrationBuilder.AlterColumn<DateTime>(
            name: "created_at",
            table: "users",
            type: "datetime2",
            nullable: false,
            oldClrType: typeof(DateTime),
            oldType: "datetime2",
            oldDefaultValueSql: "SYSUTCDATETIME()");
    }
}
