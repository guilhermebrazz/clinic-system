using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ClinicSystem.Migrations;

/// <inheritdoc />
public partial class _20261208012424_AdicionaPacientes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Pacientes",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nome = table.Column<string>(type: "text", nullable: false),
                Email = table.Column<string>(type: "text", nullable: true),
                Data_nascimento = table.Column<DateOnly>(type: "date", nullable: false),
                Cpf = table.Column<string>(type: "text", nullable: false),
                Telefone = table.Column<string>(type: "text", nullable: true),
                Endereco = table.Column<string>(type: "text", nullable: true),
                Observacoes = table.Column<string>(type: "text", nullable: true),
                Criado_em = table.Column<DateOnly>(type: "date", nullable: false),
                Criado_por_id_usuario = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Pacientes", x => x.Id);
                table.ForeignKey(
                    name: "FK_Pacientes_Usuarios_Criado_por_id_usuario",
                    column: x => x.Criado_por_id_usuario,
                    principalTable: "Usuarios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Pacientes_Criado_por_id_usuario",
            table: "Pacientes",
            column: "Criado_por_id_usuario");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Pacientes");
    }
}
