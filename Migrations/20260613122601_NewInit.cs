using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ENEM.Migrations
{
    /// <inheritdoc />
    public partial class NewInit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Institutions_States_StatesId",
                table: "Institutions");

            migrationBuilder.AlterColumn<int>(
                name: "StatesId",
                table: "Institutions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Institutions_States_StatesId",
                table: "Institutions",
                column: "StatesId",
                principalTable: "States",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Institutions_States_StatesId",
                table: "Institutions");

            migrationBuilder.AlterColumn<int>(
                name: "StatesId",
                table: "Institutions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Institutions_States_StatesId",
                table: "Institutions",
                column: "StatesId",
                principalTable: "States",
                principalColumn: "Id");
        }
    }
}
