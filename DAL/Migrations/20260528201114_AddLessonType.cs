using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddLessonType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ScheduleItems_StudentGroups_StudentGroupId",
                table: "ScheduleItems");

            migrationBuilder.DropTable(
                name: "StudentGroups");

            migrationBuilder.DropIndex(
                name: "IX_ScheduleItems_StudentGroupId",
                table: "ScheduleItems");

            migrationBuilder.DropColumn(
                name: "StudentGroupId",
                table: "ScheduleItems");

            migrationBuilder.AddColumn<string>(
                name: "LessonType",
                table: "ScheduleItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LessonType",
                table: "ScheduleItems");

            migrationBuilder.AddColumn<int>(
                name: "StudentGroupId",
                table: "ScheduleItems",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "StudentGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentGroups", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleItems_StudentGroupId",
                table: "ScheduleItems",
                column: "StudentGroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduleItems_StudentGroups_StudentGroupId",
                table: "ScheduleItems",
                column: "StudentGroupId",
                principalTable: "StudentGroups",
                principalColumn: "Id");
        }
    }
}
