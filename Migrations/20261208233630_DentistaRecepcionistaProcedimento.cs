using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ClinicSystem.Migrations;

/// <inheritdoc />
public partial class _20261208233630_DentistaRecepcionistaProcedimento : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Dentistas",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                Cro = table.Column<string>(type: "text", nullable: true),
                Especialidade = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Dentistas", x => x.Id);
                table.ForeignKey(
                    name: "FK_Dentistas_Usuarios_Id",
                    column: x => x.Id,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Procedimentos",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ClinicaId = table.Column<int>(type: "integer", nullable: false),
                Nome = table.Column<string>(type: "text", nullable: true),
                Valor = table.Column<double>(type: "double precision", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Procedimentos", x => x.Id);
                table.ForeignKey(
                    name: "FK_Procedimentos_Clinicas_ClinicaId",
                    column: x => x.ClinicaId,
                    principalTable: "Clinicas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Recepcionistas",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                Turno = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Recepcionistas", x => x.Id);
                table.ForeignKey(
                    name: "FK_Recepcionistas_Usuarios_Id",
                    column: x => x.Id,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Procedimentos_ClinicaId",
            table: "Procedimentos",
            column: "ClinicaId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Dentistas");

        migrationBuilder.DropTable(
            name: "Procedimentos");

        migrationBuilder.DropTable(
            name: "Recepcionistas");
    }
}
