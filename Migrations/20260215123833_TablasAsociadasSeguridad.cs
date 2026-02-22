using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace GestionInventario.Migrations
{
    /// <inheritdoc />
    public partial class TablasAsociadasSeguridad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "equipo_ubic",
                schema: "schinv");

            migrationBuilder.DropTable(
                name: "grupos",
                schema: "schinv");

            migrationBuilder.DropTable(
                name: "perm_tipo",
                schema: "schinv");

            migrationBuilder.DropTable(
                name: "usr_grupo",
                schema: "schinv");

            

            migrationBuilder.AddColumn<string>(
                name: "password",
                schema: "schinv",
                table: "persona",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "rolId",
                schema: "schinv",
                table: "persona",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "modulo",
                schema: "schinv",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("modulo_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "rol",
                schema: "schinv",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: true),
                    personaId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("rol_pkey", x => x.id);
                    table.ForeignKey(
                        name: "FK_rol_persona_personaId",
                        column: x => x.personaId,
                        principalSchema: "schinv",
                        principalTable: "persona",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "operacion",
                schema: "schinv",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    moduloId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("operacion_pkey", x => x.id);
                    table.ForeignKey(
                        name: "FK_operacion_modulo_moduloId",
                        column: x => x.moduloId,
                        principalSchema: "schinv",
                        principalTable: "modulo",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_operacion_moduloId",
                schema: "schinv",
                table: "operacion",
                column: "moduloId");

            migrationBuilder.CreateIndex(
                name: "IX_rol_personaId",
                schema: "schinv",
                table: "rol",
                column: "personaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "operacion",
                schema: "schinv");

            migrationBuilder.DropTable(
                name: "rol",
                schema: "schinv");

            migrationBuilder.DropTable(
                name: "modulo",
                schema: "schinv");

            migrationBuilder.DropColumn(
                name: "password",
                schema: "schinv",
                table: "persona");

            migrationBuilder.DropColumn(
                name: "rolId",
                schema: "schinv",
                table: "persona");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "schinv",
                table: "puesto",
                newName: "Id");

            migrationBuilder.CreateTable(
                name: "equipo_ubic",
                schema: "schinv",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: true),
                    id_equipo = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "grupos",
                schema: "schinv",
                columns: table => new
                {
                    id_grupo = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    descripcion = table.Column<string>(type: "text", nullable: true),
                    nombre = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("grupos_pkey", x => x.id_grupo);
                });

            migrationBuilder.CreateTable(
                name: "perm_tipo",
                schema: "schinv",
                columns: table => new
                {
                    id_grupo = table.Column<int>(type: "integer", nullable: true),
                    id_tipo = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "usr_grupo",
                schema: "schinv",
                columns: table => new
                {
                    id_grupo = table.Column<int>(type: "integer", nullable: true),
                    id_usuario = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                });
        }
    }
}
