using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskApp.Migrations
{
    /// <inheritdoc />
    public partial class newD : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaskLog_User_UserId",
                schema: "dbo",
                table: "TaskLog");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropIndex(
                name: "IX_TaskLog_UserId",
                schema: "dbo",
                table: "TaskLog");

            migrationBuilder.RenameColumn(
                name: "UserId",
                schema: "dbo",
                table: "TaskLog",
                newName: "EstimateHours");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "dbo",
                table: "TaskLog",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                schema: "dbo",
                table: "TaskLog",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_TaskLog_Id",
                schema: "dbo",
                table: "TaskLog",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_TaskLog_Title",
                schema: "dbo",
                table: "TaskLog",
                column: "Title",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TaskLog_Id",
                schema: "dbo",
                table: "TaskLog");

            migrationBuilder.DropIndex(
                name: "IX_TaskLog_Title",
                schema: "dbo",
                table: "TaskLog");

            migrationBuilder.DropColumn(
                name: "Category",
                schema: "dbo",
                table: "TaskLog");

            migrationBuilder.RenameColumn(
                name: "EstimateHours",
                schema: "dbo",
                table: "TaskLog",
                newName: "UserId");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "dbo",
                table: "TaskLog",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TaskLog_UserId",
                schema: "dbo",
                table: "TaskLog",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_TaskLog_User_UserId",
                schema: "dbo",
                table: "TaskLog",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");
        }
    }
}
