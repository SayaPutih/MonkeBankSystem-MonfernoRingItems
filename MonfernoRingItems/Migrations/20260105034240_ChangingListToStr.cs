using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonfernoRingItems.Migrations
{
    /// <inheritdoc />
    public partial class ChangingListToStr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "makingStep",
                table: "Foods",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "totalGr",
                table: "FoodIngredientsUsage",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "pricePerKg",
                table: "FoodIngredients",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "makingStep",
                table: "Foods");

            migrationBuilder.DropColumn(
                name: "totalGr",
                table: "FoodIngredientsUsage");

            migrationBuilder.DropColumn(
                name: "pricePerKg",
                table: "FoodIngredients");
        }
    }
}
