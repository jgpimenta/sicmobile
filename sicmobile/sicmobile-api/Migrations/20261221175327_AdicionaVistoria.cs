using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SicMobile.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaVistoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "VistoriaId",
                table: "RespostasVistoria",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "Vistorias",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjetoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InstalacaoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ChecklistId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VistoriadorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DtInicioUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DtConclusaoUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Observacao = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DtCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DtAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vistorias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vistorias_Checklists_ChecklistId",
                        column: x => x.ChecklistId,
                        principalTable: "Checklists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Vistorias_Instalacoes_InstalacaoId",
                        column: x => x.InstalacaoId,
                        principalTable: "Instalacoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Vistorias_Projetos_ProjetoId",
                        column: x => x.ProjetoId,
                        principalTable: "Projetos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Vistorias_Usuarios_VistoriadorId",
                        column: x => x.VistoriadorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RespostasVistoria_ClientId",
                table: "RespostasVistoria",
                column: "ClientId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RespostasVistoria_ItemChecklistId",
                table: "RespostasVistoria",
                column: "ItemChecklistId");

            migrationBuilder.CreateIndex(
                name: "IX_RespostasVistoria_UsuarioId",
                table: "RespostasVistoria",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_RespostasVistoria_VistoriaId_ItemChecklistId",
                table: "RespostasVistoria",
                columns: new[] { "VistoriaId", "ItemChecklistId" });

            migrationBuilder.CreateIndex(
                name: "IX_Vistorias_ChecklistId",
                table: "Vistorias",
                column: "ChecklistId");

            migrationBuilder.CreateIndex(
                name: "IX_Vistorias_ClientId",
                table: "Vistorias",
                column: "ClientId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vistorias_InstalacaoId",
                table: "Vistorias",
                column: "InstalacaoId");

            migrationBuilder.CreateIndex(
                name: "IX_Vistorias_ProjetoId_Status",
                table: "Vistorias",
                columns: new[] { "ProjetoId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Vistorias_VistoriadorId",
                table: "Vistorias",
                column: "VistoriadorId");

            migrationBuilder.AddForeignKey(
                name: "FK_RespostasVistoria_ItensChecklist_ItemChecklistId",
                table: "RespostasVistoria",
                column: "ItemChecklistId",
                principalTable: "ItensChecklist",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RespostasVistoria_Usuarios_UsuarioId",
                table: "RespostasVistoria",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RespostasVistoria_Vistorias_VistoriaId",
                table: "RespostasVistoria",
                column: "VistoriaId",
                principalTable: "Vistorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RespostasVistoria_ItensChecklist_ItemChecklistId",
                table: "RespostasVistoria");

            migrationBuilder.DropForeignKey(
                name: "FK_RespostasVistoria_Usuarios_UsuarioId",
                table: "RespostasVistoria");

            migrationBuilder.DropForeignKey(
                name: "FK_RespostasVistoria_Vistorias_VistoriaId",
                table: "RespostasVistoria");

            migrationBuilder.DropTable(
                name: "Vistorias");

            migrationBuilder.DropIndex(
                name: "IX_RespostasVistoria_ClientId",
                table: "RespostasVistoria");

            migrationBuilder.DropIndex(
                name: "IX_RespostasVistoria_ItemChecklistId",
                table: "RespostasVistoria");

            migrationBuilder.DropIndex(
                name: "IX_RespostasVistoria_UsuarioId",
                table: "RespostasVistoria");

            migrationBuilder.DropIndex(
                name: "IX_RespostasVistoria_VistoriaId_ItemChecklistId",
                table: "RespostasVistoria");

            migrationBuilder.DropColumn(
                name: "VistoriaId",
                table: "RespostasVistoria");
        }
    }
}
