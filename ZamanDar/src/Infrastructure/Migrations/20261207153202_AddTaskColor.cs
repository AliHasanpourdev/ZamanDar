using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZamanDar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskColor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "color",
                table: "tasks",
                type: "character varying(7)",
                maxLength: 7,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_tasks_color",
                table: "tasks",
                sql: "color IS NULL OR color ~ '^#[0-9A-Fa-f]{6}$'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_tasks_color",
                table: "tasks");

            migrationBuilder.DropColumn(
                name: "color",
                table: "tasks");
        }
    }
}
