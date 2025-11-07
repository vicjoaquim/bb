using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Comunicação_e_Assembleias.Migrations
{
    /// <inheritdoc />
    public partial class AtualizarManutencao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Manutencoes_AspNetUsers_AutorId",
                table: "Manutencoes");

            migrationBuilder.RenameColumn(
                name: "Data",
                table: "Manutencoes",
                newName: "DataInicio");

            migrationBuilder.AlterColumn<string>(
                name: "AutorId",
                table: "Manutencoes",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataFim",
                table: "Manutencoes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Local",
                table: "Manutencoes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Manutencoes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Manutencoes_AspNetUsers_AutorId",
                table: "Manutencoes",
                column: "AutorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Manutencoes_AspNetUsers_AutorId",
                table: "Manutencoes");

            migrationBuilder.DropColumn(
                name: "DataFim",
                table: "Manutencoes");

            migrationBuilder.DropColumn(
                name: "Local",
                table: "Manutencoes");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Manutencoes");

            migrationBuilder.RenameColumn(
                name: "DataInicio",
                table: "Manutencoes",
                newName: "Data");

            migrationBuilder.AlterColumn<string>(
                name: "AutorId",
                table: "Manutencoes",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_Manutencoes_AspNetUsers_AutorId",
                table: "Manutencoes",
                column: "AutorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
