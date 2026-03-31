using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeportedPizza.Migrations
{
    /// <inheritdoc />
    public partial class AddActivoAPedidos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Fecha_Inicio",
                table: "Ventas",
                newName: "FechaInicio");

            migrationBuilder.RenameColumn(
                name: "Fecha_Fin",
                table: "Ventas",
                newName: "FechaFin");

            migrationBuilder.RenameColumn(
                name: "Precio_media",
                table: "Pizzas",
                newName: "PrecioMedia");

            migrationBuilder.RenameColumn(
                name: "Precio_entera",
                table: "Pizzas",
                newName: "PrecioEntera");

            migrationBuilder.RenameColumn(
                name: "Total_pizza",
                table: "Pedidos",
                newName: "TotalPizza");

            migrationBuilder.RenameColumn(
                name: "Detalle_descuento",
                table: "Pedidos",
                newName: "DetalleDescuento");

            migrationBuilder.RenameColumn(
                name: "Detalle_agregado",
                table: "Pedidos",
                newName: "DetalleAgregado");

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Pedidos",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Pedidos");

            migrationBuilder.RenameColumn(
                name: "FechaInicio",
                table: "Ventas",
                newName: "Fecha_Inicio");

            migrationBuilder.RenameColumn(
                name: "FechaFin",
                table: "Ventas",
                newName: "Fecha_Fin");

            migrationBuilder.RenameColumn(
                name: "PrecioMedia",
                table: "Pizzas",
                newName: "Precio_media");

            migrationBuilder.RenameColumn(
                name: "PrecioEntera",
                table: "Pizzas",
                newName: "Precio_entera");

            migrationBuilder.RenameColumn(
                name: "TotalPizza",
                table: "Pedidos",
                newName: "Total_pizza");

            migrationBuilder.RenameColumn(
                name: "DetalleDescuento",
                table: "Pedidos",
                newName: "Detalle_descuento");

            migrationBuilder.RenameColumn(
                name: "DetalleAgregado",
                table: "Pedidos",
                newName: "Detalle_agregado");
        }
    }
}
