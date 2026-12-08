using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZamanDar.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskDependenciesAndRelativeReminders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "minutes_before_due",
                table: "reminders",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "task_dependencies",
                columns: table => new
                {
                    task_id = table.Column<int>(type: "integer", nullable: false),
                    prerequisite_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_task_dependencies", x => new { x.task_id, x.prerequisite_id });
                    table.CheckConstraint("ck_task_dependencies_distinct", "task_id <> prerequisite_id");
                    table.ForeignKey(
                        name: "fk_task_dependencies_prerequisite",
                        column: x => x.prerequisite_id,
                        principalTable: "tasks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_task_dependencies_task",
                        column: x => x.task_id,
                        principalTable: "tasks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_task_dependencies_prerequisite",
                table: "task_dependencies",
                column: "prerequisite_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "task_dependencies");

            migrationBuilder.DropColumn(
                name: "minutes_before_due",
                table: "reminders");
        }
    }
}
