using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SicMobile.Api.Migrations
{
    /// <inheritdoc />
    public partial class RemoveEntidades : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Projetos_Entidades_EntidadeId",
                table: "Projetos");

            migrationBuilder.DropTable(
                name: "VinculosEntidadeUsuario");

            migrationBuilder.DropTable(
                name: "Entidades");

            migrationBuilder.DropIndex(
                name: "IX_Projetos_EntidadeId",
                table: "Projetos");

            migrationBuilder.DropColumn(
                name: "EntidadeId",
                table: "Projetos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EntidadeId",
                table: "Projetos",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Entidades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    Cnpj = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DtAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DtCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RazaoSocial = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sigla = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Telefone = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Entidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VinculosEntidadeUsuario",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    DtAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DtCriacao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VinculosEntidadeUsuario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VinculosEntidadeUsuario_Entidades_EntidadeId",
                        column: x => x.EntidadeId,
                        principalTable: "Entidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VinculosEntidadeUsuario_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Projetos_EntidadeId",
                table: "Projetos",
                column: "EntidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_VinculosEntidadeUsuario_EntidadeId",
                table: "VinculosEntidadeUsuario",
                column: "EntidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_VinculosEntidadeUsuario_UsuarioId",
                table: "VinculosEntidadeUsuario",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Projetos_Entidades_EntidadeId",
                table: "Projetos",
                column: "EntidadeId",
                principalTable: "Entidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
