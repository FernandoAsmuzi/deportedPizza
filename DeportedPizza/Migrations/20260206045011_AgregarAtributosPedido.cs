using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeportedPizza.Migrations
{
    /// <inheritdoc />
    public partial class AgregarAtributosPedido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "delivery",
                table: "Pedidos",
                newName: "Delivery");

            migrationBuilder.AddColumn<int>(
                name: "Agregado",
                table: "Pedidos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Media",
                table: "Pedidos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Agregado",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "Media",
                table: "Pedidos");

            migrationBuilder.RenameColumn(
                name: "Delivery",
                table: "Pedidos",
                newName: "delivery");
        }
    }
}
