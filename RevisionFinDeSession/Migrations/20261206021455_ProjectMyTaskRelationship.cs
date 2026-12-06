using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RevisionFinDeSession.Migrations
{
    /// <inheritdoc />
    public partial class ProjectMyTaskRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.RenameColumn(
                name: "ProjetId",
                table: "MyTasks",
                newName: "ProjectId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Projects",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_MyTasks_ProjectId",
                table: "MyTasks",
                column: "ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_MyTasks_Projects_ProjectId",
                table: "MyTasks",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MyTasks_Projects_ProjectId",
                table: "MyTasks");

            migrationBuilder.DropIndex(
                name: "IX_MyTasks_ProjectId",
                table: "MyTasks");

            migrationBuilder.RenameColumn(
                name: "ProjectId",
                table: "MyTasks",
                newName: "ProjetId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.AddColumn<int>(
                name: "MyTaskID",
                table: "Projects",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProjectsId",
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
    }
}
