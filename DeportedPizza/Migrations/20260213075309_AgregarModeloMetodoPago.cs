using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeportedPizza.Migrations
{
    /// <inheritdoc />
    public partial class AgregarModeloMetodoPago : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MetodoPagoId",
                table: "Pedidos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MetodoPagos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Metodo = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MetodoPagos", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_MetodoPagoId",
                table: "Pedidos",
                column: "MetodoPagoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pedidos_MetodoPagos_MetodoPagoId",
                table: "Pedidos",
                column: "MetodoPagoId",
                principalTable: "MetodoPagos",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pedidos_MetodoPagos_MetodoPagoId",
                table: "Pedidos");

            migrationBuilder.DropTable(
                name: "MetodoPagos");

            migrationBuilder.DropIndex(
                name: "IX_Pedidos_MetodoPagoId",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "MetodoPagoId",
                table: "Pedidos");
        }
    }
}
