using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionInventario.Migrations
{
    /// <inheritdoc />
    public partial class AgregarRelacionEstadosEquipos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "estado",
                schema: "schinv",
                table: "equipos");

            migrationBuilder.AlterColumn<string>(
                name: "serie",
                schema: "schinv",
                table: "equipos",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "modelo",
                schema: "schinv",
                table: "equipos",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "marca",
                schema: "schinv",
                table: "equipos",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "fecha_ingreso",
                schema: "schinv",
                table: "equipos",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "estado_id",
                schema: "schinv",
                table: "equipos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_equipos_estado_id",
                schema: "schinv",
                table: "equipos",
                column: "estado_id");

            migrationBuilder.AddForeignKey(
                name: "FK_equipos_estados_estado_id",
                schema: "schinv",
                table: "equipos",
                column: "estado_id",
                principalSchema: "schinv",
                principalTable: "estados",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_equipos_estados_estado_id",
                schema: "schinv",
                table: "equipos");

            migrationBuilder.DropIndex(
                name: "IX_equipos_estado_id",
                schema: "schinv",
                table: "equipos");

            migrationBuilder.DropColumn(
                name: "estado_id",
                schema: "schinv",
                table: "equipos");

            migrationBuilder.AlterColumn<string>(
                name: "serie",
                schema: "schinv",
                table: "equipos",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "modelo",
                schema: "schinv",
                table: "equipos",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "marca",
                schema: "schinv",
                table: "equipos",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<DateTime>(
                name: "fecha_ingreso",
                schema: "schinv",
                table: "equipos",
                type: "timestamp without time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");

            migrationBuilder.AddColumn<string>(
                name: "estado",
                schema: "schinv",
                table: "equipos",
                type: "text",
                nullable: true);
        }
    }
}
