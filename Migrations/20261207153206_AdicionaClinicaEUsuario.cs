using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ClinicSystem.Migrations;

/// <inheritdoc />
public partial class _20261207153206_AdicionaClinicaEUsuario : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Clinicas",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nome = table.Column<string>(type: "text", nullable: true),
                Cnpj = table.Column<string>(type: "text", nullable: true),
                Telefone = table.Column<string>(type: "text", nullable: true),
                Endereco = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clinicas", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Usuario",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nome = table.Column<string>(type: "text", nullable: true),
                Senha_hash = table.Column<string>(type: "text", nullable: true),
                Admin = table.Column<int>(type: "integer", nullable: false),
                Ativo = table.Column<bool>(type: "boolean", nullable: false),
                ClinicaId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Usuario", x => x.Id);
                table.ForeignKey(
                    name: "FK_Usuario_Clinicas_ClinicaId",
                    column: x => x.ClinicaId,
                    principalTable: "Clinicas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Usuario_ClinicaId",
            table: "Usuario",
            column: "ClinicaId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Usuario");

        migrationBuilder.DropTable(
            name: "Clinicas");
    }
}
