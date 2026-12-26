using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Itsmi.Api.Migrations;

/// <inheritdoc />
public partial class _20261225144459_SyncModel : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RestartSequence(
            name: "TicketReferenceSequence",
            startValue: 1L);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RestartSequence(
            name: "TicketReferenceSequence",
            startValue: 0L);
    }
}
