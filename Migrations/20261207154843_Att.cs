using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicSystem.Migrations;

/// <inheritdoc />
public partial class _20261207154843_Att : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Usuario_Clinicas_ClinicaId",
            table: "Usuario");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Usuario",
            table: "Usuario");

        migrationBuilder.RenameTable(
            name: "Usuario",
            newName: "Usuarios");

        migrationBuilder.RenameIndex(
            name: "IX_Usuario_ClinicaId",
            table: "Usuarios",
            newName: "IX_Usuarios_ClinicaId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Usuarios",
            table: "Usuarios",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Usuarios_Clinicas_ClinicaId",
            table: "Usuarios",
            column: "ClinicaId",
            principalTable: "Clinicas",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Usuarios_Clinicas_ClinicaId",
            table: "Usuarios");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Usuarios",
            table: "Usuarios");

        migrationBuilder.RenameTable(
            name: "Usuarios",
            newName: "Usuario");

        migrationBuilder.RenameIndex(
            name: "IX_Usuarios_ClinicaId",
            table: "Usuario",
            newName: "IX_Usuario_ClinicaId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Usuario",
            table: "Usuario",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Usuario_Clinicas_ClinicaId",
            table: "Usuario",
            column: "ClinicaId",
            principalTable: "Clinicas",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
