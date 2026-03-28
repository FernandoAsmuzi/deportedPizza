using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeportedPizza.Migrations
{
    /// <inheritdoc />
    public partial class AgregarDatosPizza : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Precio",
                table: "Pizzas",
                newName: "Precio_media");

            migrationBuilder.AddColumn<decimal>(
                name: "Precio_entera",
                table: "Pizzas",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Precio_entera",
                table: "Pizzas");

            migrationBuilder.RenameColumn(
                name: "Precio_media",
                table: "Pizzas",
                newName: "Precio");
        }
    }
}
