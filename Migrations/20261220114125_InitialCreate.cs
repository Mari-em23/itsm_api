using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Itsmi.Api.Migrations;

/// <inheritdoc />
public partial class _20261220114125_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "categories",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false),
                label = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                description = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_categories", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "incident_reopening_request_statuses",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false),
                label = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_incident_reopening_request_statuses", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "incident_statuses",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false),
                label = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_incident_statuses", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "priorities",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false),
                label = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_priorities", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "roles",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false),
                label = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_roles", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                first_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                last_name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                password_hash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                is_active = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_users", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "user_roles",
            columns: table => new
            {
                user_id = table.Column<int>(type: "int", nullable: false),
                role_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_roles", x => new { x.user_id, x.role_id });
                table.ForeignKey(
                    name: "fk_user_roles_roles_role_id",
                    column: x => x.role_id,
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_user_roles_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "categories",
            columns: new[] { "id", "description", "label" },
            values: new object[,]
            {
                { 1, "Issues related to hardware components.", "Hardware" },
                { 2, "Issues related to software applications.", "Software" },
                { 3, "Issues related to network connectivity and performance.", "Network" },
                { 4, "Issues related to user access and account management.", "Access and accounts" },
                { 5, "Issues related to email services and configurations.", "Email" },
                { 6, "Issues related to printing devices and print jobs.", "Printing" },
                { 7, "Issues that do not fall under other categories.", "Other" }
            });

        migrationBuilder.InsertData(
            table: "incident_reopening_request_statuses",
            columns: new[] { "id", "label" },
            values: new object[,]
            {
                { 1, "Pending" },
                { 2, "Accepted" },
                { 3, "Rejected" }
            });

        migrationBuilder.InsertData(
            table: "incident_statuses",
            columns: new[] { "id", "label" },
            values: new object[,]
            {
                { 1, "Pending" },
                { 2, "Ongoing" },
                { 3, "Done" },
                { 4, "Cancelled" }
            });

        migrationBuilder.InsertData(
            table: "priorities",
            columns: new[] { "id", "label" },
            values: new object[,]
            {
                { 1, "Low" },
                { 2, "Medium" },
                { 3, "High" },
                { 4, "Critical" }
            });

        migrationBuilder.InsertData(
            table: "roles",
            columns: new[] { "id", "label" },
            values: new object[,]
            {
                { 1, "Administrator" },
                { 2, "Technician" },
                { 3, "Employee" }
            });

        migrationBuilder.CreateIndex(
            name: "ix_categories_label",
            table: "categories",
            column: "label",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_incident_reopening_request_statuses_label",
            table: "incident_reopening_request_statuses",
            column: "label",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_incident_statuses_label",
            table: "incident_statuses",
            column: "label",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_priorities_label",
            table: "priorities",
            column: "label",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_roles_label",
            table: "roles",
            column: "label",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_user_roles_role_id",
            table: "user_roles",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_users_email",
            table: "users",
            column: "email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_users_username",
            table: "users",
            column: "username",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "categories");

        migrationBuilder.DropTable(
            name: "incident_reopening_request_statuses");

        migrationBuilder.DropTable(
            name: "incident_statuses");

        migrationBuilder.DropTable(
            name: "priorities");

        migrationBuilder.DropTable(
            name: "user_roles");

        migrationBuilder.DropTable(
            name: "roles");

        migrationBuilder.DropTable(
            name: "users");
    }
}
