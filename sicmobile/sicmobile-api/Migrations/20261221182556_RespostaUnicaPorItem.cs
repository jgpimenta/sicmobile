using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SicMobile.Api.Migrations
{
    /// <inheritdoc />
    public partial class RespostaUnicaPorItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RespostasVistoria_VistoriaId_ItemChecklistId",
                table: "RespostasVistoria");

            migrationBuilder.CreateIndex(
                name: "IX_RespostasVistoria_VistoriaId_ItemChecklistId",
                table: "RespostasVistoria",
                columns: new[] { "VistoriaId", "ItemChecklistId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RespostasVistoria_VistoriaId_ItemChecklistId",
                table: "RespostasVistoria");

            migrationBuilder.CreateIndex(
                name: "IX_RespostasVistoria_VistoriaId_ItemChecklistId",
                table: "RespostasVistoria",
                columns: new[] { "VistoriaId", "ItemChecklistId" });
        }
    }
}
