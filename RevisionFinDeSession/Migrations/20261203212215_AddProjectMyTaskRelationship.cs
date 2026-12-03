using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RevisionFinDeSession.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectMyTaskRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MyTaskID",
                table: "Projects",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MyTasks",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Comments",
                table: "MyTasks",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "ProjectsId",
                table: "MyTasks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProjetId",
                table: "MyTasks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_MyTasks_ProjectsId",
                table: "MyTasks",
                column: "ProjectsId");

            migrationBuilder.AddForeignKey(
                name: "FK_MyTasks_Projects_ProjectsId",
                table: "MyTasks",
                column: "ProjectsId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MyTasks_Projects_ProjectsId",
                table: "MyTasks");

            migrationBuilder.DropIndex(
                name: "IX_MyTasks_ProjectsId",
                table: "MyTasks");

            migrationBuilder.DropColumn(
                name: "MyTaskID",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ProjectsId",
                table: "MyTasks");

            migrationBuilder.DropColumn(
                name: "ProjetId",
                table: "MyTasks");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MyTasks",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<string>(
                name: "Comments",
                table: "MyTasks",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1024)",
                oldMaxLength: 1024);
        }
    }
}
