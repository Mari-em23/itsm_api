using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Itsmi.Api.Migrations;

/// <inheritdoc />
public partial class _20261224103320_AddTicketSequence : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateSequence<int>(
            name: "TicketReferenceSequence",
            startValue: 0L);

        migrationBuilder.AlterColumn<string>(
            name: "ticket_reference",
            table: "incidents",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValueSql: "CONCAT('TICKET-', YEAR(GETUTCDATE()), '-', FORMAT(NEXT VALUE FOR TicketReferenceSequence, '000000'))",
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "ticket_reference",
            table: "incidents",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100,
            oldDefaultValueSql: "CONCAT('TICKET-', YEAR(GETUTCDATE()), '-', FORMAT(NEXT VALUE FOR TicketReferenceSequence, '000000'))");

        migrationBuilder.DropSequence(
            name: "TicketReferenceSequence");
    }
}
