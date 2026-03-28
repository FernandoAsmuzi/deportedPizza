using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeportedPizza.Migrations
{
    /// <inheritdoc />
    public partial class AgregarMasAtributos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Descuento",
                table: "Pedidos",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Total_pizza",
                table: "Pedidos",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Descuento",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "Total_pizza",
                table: "Pedidos");
        }
    }
}
