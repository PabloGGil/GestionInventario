using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionInventario.Migrations
{
    /// <inheritdoc />
    public partial class RelacionNNRolOperacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rol_operacion",
                schema: "schinv",
                columns: table => new
                {
                    rolId = table.Column<int>(type: "integer", nullable: false),
                    operacionId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("rol_operacion_pkey", x => new { x.rolId, x.operacionId });
                    table.ForeignKey(
                        name: "fk_rol_operaciones_operacion",
                        column: x => x.operacionId,
                        principalSchema: "schinv",
                        principalTable: "rol",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_rol_operaciones_rol",
                        column: x => x.rolId,
                        principalSchema: "schinv",
                        principalTable: "operacion",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Rol_operacion_operacionId",
                schema: "schinv",
                table: "Rol_operacion",
                column: "operacionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rol_operacion",
                schema: "schinv");
        }
    }
}
