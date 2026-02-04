using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionInventario.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCamposyRelacionesTablaPuesto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "duenio",
                schema: "schinv",
                table: "puesto");

            migrationBuilder.AlterColumn<string>(
                name: "nombre",
                schema: "schinv",
                table: "puesto",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DuenioId",
                schema: "schinv",
                table: "puesto",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ResponsableID",
                schema: "schinv",
                table: "puesto",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "nombre",
                schema: "schinv",
                table: "persona",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DuenioId",
                schema: "schinv",
                table: "puesto");

            migrationBuilder.DropColumn(
                name: "ResponsableID",
                schema: "schinv",
                table: "puesto");

            migrationBuilder.AlterColumn<string>(
                name: "nombre",
                schema: "schinv",
                table: "puesto",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<int>(
                name: "duenio",
                schema: "schinv",
                table: "puesto",
                type: "integer",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "nombre",
                schema: "schinv",
                table: "persona",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");
        }
    }
}
