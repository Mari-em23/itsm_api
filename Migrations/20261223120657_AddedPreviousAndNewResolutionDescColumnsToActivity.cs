using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Itsmi.Api.Migrations;

/// <inheritdoc />
public partial class _20261223120657_AddedPreviousAndNewResolutionDescColumnsToActivity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "new_resolution_description",
            table: "incident_activities",
            type: "nvarchar(2000)",
            maxLength: 2000,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "previous_resolution_description",
            table: "incident_activities",
            type: "nvarchar(2000)",
            maxLength: 2000,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "new_resolution_description",
            table: "incident_activities");

        migrationBuilder.DropColumn(
            name: "previous_resolution_description",
            table: "incident_activities");
    }
}
