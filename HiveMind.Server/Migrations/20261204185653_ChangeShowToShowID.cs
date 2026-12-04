using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HiveMind.Server.Migrations
{
    /// <inheritdoc />
    public partial class ChangeShowToShowID : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Show",
                table: "ProgramRotations");

            migrationBuilder.AddColumn<int>(
                name: "ShowId",
                table: "ProgramRotations",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Value",
                value: "./");

            migrationBuilder.CreateIndex(
                name: "IX_ProgramRotations_ShowId",
                table: "ProgramRotations",
                column: "ShowId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProgramRotations_Shows_ShowId",
                table: "ProgramRotations",
                column: "ShowId",
                principalTable: "Shows",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProgramRotations_Shows_ShowId",
                table: "ProgramRotations");

            migrationBuilder.DropIndex(
                name: "IX_ProgramRotations_ShowId",
                table: "ProgramRotations");

            migrationBuilder.DropColumn(
                name: "ShowId",
                table: "ProgramRotations");

            migrationBuilder.AddColumn<string>(
                name: "Show",
                table: "ProgramRotations",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Settings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Value",
                value: "/");
        }
    }
}
