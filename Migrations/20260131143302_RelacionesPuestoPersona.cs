using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionInventario.Migrations
{
    /// <inheritdoc />
    public partial class RelacionesPuestoPersona : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ResponsableID",
                schema: "schinv",
                table: "puesto",
                newName: "ResponsableId");

            migrationBuilder.RenameColumn(
                name: "id_puesto",
                schema: "schinv",
                table: "puesto",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "id_persona",
                schema: "schinv",
                table: "persona",
                newName: "Id");

            migrationBuilder.AlterColumn<int>(
                name: "ResponsableId",
                schema: "schinv",
                table: "puesto",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "DuenioId",
                schema: "schinv",
                table: "puesto",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.CreateIndex(
                name: "IX_puesto_DuenioId",
                schema: "schinv",
                table: "puesto",
                column: "DuenioId");

            migrationBuilder.CreateIndex(
                name: "IX_puesto_ResponsableId",
                schema: "schinv",
                table: "puesto",
                column: "ResponsableId");

            migrationBuilder.AddForeignKey(
                name: "FK_puesto_persona_DuenioId",
                schema: "schinv",
                table: "puesto",
                column: "DuenioId",
                principalSchema: "schinv",
                principalTable: "persona",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_puesto_persona_ResponsableId",
                schema: "schinv",
                table: "puesto",
                column: "ResponsableId",
                principalSchema: "schinv",
                principalTable: "persona",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_puesto_persona_DuenioId",
                schema: "schinv",
                table: "puesto");

            migrationBuilder.DropForeignKey(
                name: "FK_puesto_persona_ResponsableId",
                schema: "schinv",
                table: "puesto");

            migrationBuilder.DropIndex(
                name: "IX_puesto_DuenioId",
                schema: "schinv",
                table: "puesto");

            migrationBuilder.DropIndex(
                name: "IX_puesto_ResponsableId",
                schema: "schinv",
                table: "puesto");

            migrationBuilder.RenameColumn(
                name: "ResponsableId",
                schema: "schinv",
                table: "puesto",
                newName: "ResponsableID");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "schinv",
                table: "persona",
                newName: "id_persona");

            migrationBuilder.AlterColumn<int>(
                name: "ResponsableID",
                schema: "schinv",
                table: "puesto",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DuenioId",
                schema: "schinv",
                table: "puesto",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);
        }
    }
}
