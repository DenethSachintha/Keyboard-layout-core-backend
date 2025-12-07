using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fyp_core_backend.Migrations
{
    /// <inheritdoc />
    public partial class secondmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KeyMappings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkflowProcessItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SystemKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VirtualKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SystemShift = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VirtualShift = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KeyMappings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowProcessItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkflowProcessId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SubComponentCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowProcessItems", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KeyMappings");

            migrationBuilder.DropTable(
                name: "WorkflowProcessItems");
        }
    }
}
