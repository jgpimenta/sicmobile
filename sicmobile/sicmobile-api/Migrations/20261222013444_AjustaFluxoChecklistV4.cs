using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SicMobile.Api.Migrations
{
    /// <inheritdoc />
    public partial class AjustaFluxoChecklistV4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Projetos_Entidades_EntidadeId",
                table: "Projetos");

            migrationBuilder.DropIndex(
                name: "IX_RespostasVistoria_VistoriaId_ItemChecklistId",
                table: "RespostasVistoria");

            migrationBuilder.CreateSequence<int>(
                name: "SeqNumeroSicmobile");

            // Sem cache: reiniciar o SQL Server não pula números. O EF não tem API para isso.
            migrationBuilder.Sql("EXEC(N'ALTER SEQUENCE [SeqNumeroSicmobile] NO CACHE');");

            migrationBuilder.AlterColumn<Guid>(
                name: "VistoriaId",
                table: "RespostasVistoria",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<int>(
                name: "Valor",
                table: "RespostasVistoria",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Justificativa",
                table: "RespostasVistoria",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoReprovacao",
                table: "RespostasVistoria",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Resultado",
                table: "RespostasVistoria",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "EntidadeId",
                table: "Projetos",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<int>(
                name: "NumeroSicmobile",
                table: "Projetos",
                type: "int",
                nullable: false,
                defaultValueSql: "NEXT VALUE FOR [SeqNumeroSicmobile]");

            migrationBuilder.AddColumn<DateTime>(
                name: "DtValidacaoUtc",
                table: "ItensChecklist",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotivoReprovacao",
                table: "ItensChecklist",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Situacao",
                table: "ItensChecklist",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<byte[]>(
                name: "Versao",
                table: "ItensChecklist",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<Guid>(
                name: "CriadoPorId",
                table: "Checklists",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "DataEntrega",
                table: "Checklists",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DtValidacaoFinalUtc",
                table: "Checklists",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nome",
                table: "Checklists",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Situacao",
                table: "Checklists",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<byte[]>(
                name: "Versao",
                table: "Checklists",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            // Checklists que já existiam passam a ter o código como nome.
            migrationBuilder.Sql("EXEC(N'UPDATE [Checklists] SET [Nome] = LEFT([Codigo], 200)');");

            migrationBuilder.CreateTable(
                name: "ChecklistExecutores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChecklistId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DtCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DtAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChecklistExecutores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChecklistExecutores_Checklists_ChecklistId",
                        column: x => x.ChecklistId,
                        principalTable: "Checklists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChecklistExecutores_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RespostasVistoria_VistoriaId_ItemChecklistId",
                table: "RespostasVistoria",
                columns: new[] { "VistoriaId", "ItemChecklistId" },
                unique: true,
                filter: "[VistoriaId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Projetos_NumeroSicmobile",
                table: "Projetos",
                column: "NumeroSicmobile",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Checklists_CriadoPorId",
                table: "Checklists",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_ChecklistExecutores_ChecklistId_UsuarioId",
                table: "ChecklistExecutores",
                columns: new[] { "ChecklistId", "UsuarioId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChecklistExecutores_UsuarioId",
                table: "ChecklistExecutores",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Checklists_Usuarios_CriadoPorId",
                table: "Checklists",
                column: "CriadoPorId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Projetos_Entidades_EntidadeId",
                table: "Projetos",
                column: "EntidadeId",
                principalTable: "Entidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Checklists_Usuarios_CriadoPorId",
                table: "Checklists");

            migrationBuilder.DropForeignKey(
                name: "FK_Projetos_Entidades_EntidadeId",
                table: "Projetos");

            migrationBuilder.DropTable(
                name: "ChecklistExecutores");

            migrationBuilder.DropIndex(
                name: "IX_RespostasVistoria_VistoriaId_ItemChecklistId",
                table: "RespostasVistoria");

            migrationBuilder.DropIndex(
                name: "IX_Projetos_NumeroSicmobile",
                table: "Projetos");

            migrationBuilder.DropIndex(
                name: "IX_Checklists_CriadoPorId",
                table: "Checklists");

            migrationBuilder.DropColumn(
                name: "Justificativa",
                table: "RespostasVistoria");

            migrationBuilder.DropColumn(
                name: "MotivoReprovacao",
                table: "RespostasVistoria");

            migrationBuilder.DropColumn(
                name: "Resultado",
                table: "RespostasVistoria");

            migrationBuilder.DropColumn(
                name: "NumeroSicmobile",
                table: "Projetos");

            migrationBuilder.DropColumn(
                name: "DtValidacaoUtc",
                table: "ItensChecklist");

            migrationBuilder.DropColumn(
                name: "MotivoReprovacao",
                table: "ItensChecklist");

            migrationBuilder.DropColumn(
                name: "Situacao",
                table: "ItensChecklist");

            migrationBuilder.DropColumn(
                name: "Versao",
                table: "ItensChecklist");

            migrationBuilder.DropColumn(
                name: "CriadoPorId",
                table: "Checklists");

            migrationBuilder.DropColumn(
                name: "DataEntrega",
                table: "Checklists");

            migrationBuilder.DropColumn(
                name: "DtValidacaoFinalUtc",
                table: "Checklists");

            migrationBuilder.DropColumn(
                name: "Nome",
                table: "Checklists");

            migrationBuilder.DropColumn(
                name: "Situacao",
                table: "Checklists");

            migrationBuilder.DropColumn(
                name: "Versao",
                table: "Checklists");

            migrationBuilder.DropSequence(
                name: "SeqNumeroSicmobile");

            migrationBuilder.AlterColumn<Guid>(
                name: "VistoriaId",
                table: "RespostasVistoria",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Valor",
                table: "RespostasVistoria",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "EntidadeId",
                table: "Projetos",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RespostasVistoria_VistoriaId_ItemChecklistId",
                table: "RespostasVistoria",
                columns: new[] { "VistoriaId", "ItemChecklistId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Projetos_Entidades_EntidadeId",
                table: "Projetos",
                column: "EntidadeId",
                principalTable: "Entidades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
