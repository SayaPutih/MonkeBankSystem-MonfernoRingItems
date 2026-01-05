using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonfernoRingItems.Migrations
{
    /// <inheritdoc />
    public partial class addingfoodtodatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FoodIngredients",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ingredientName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sugarPerGram = table.Column<double>(type: "float", nullable: false),
                    saltPerGram = table.Column<double>(type: "float", nullable: false),
                    carbsPerGram = table.Column<double>(type: "float", nullable: false),
                    proteinPerGram = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodIngredients", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Foods",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    foodName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    carbsPerGram = table.Column<double>(type: "float", nullable: false),
                    proteinPerGram = table.Column<double>(type: "float", nullable: false),
                    price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Foods", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "FoodIngredientUsage",
                columns: table => new
                {
                    foodId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    foodIngredientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodIngredientUsage", x => new { x.foodId, x.foodIngredientId });
                    table.ForeignKey(
                        name: "FK_FoodIngredientUsage_FoodIngredients_foodIngredientId",
                        column: x => x.foodIngredientId,
                        principalTable: "FoodIngredients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FoodIngredientUsage_Foods_foodId",
                        column: x => x.foodId,
                        principalTable: "Foods",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FoodIngredientUsage_foodIngredientId",
                table: "FoodIngredientUsage",
                column: "foodIngredientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FoodIngredientUsage");

            migrationBuilder.DropTable(
                name: "FoodIngredients");

            migrationBuilder.DropTable(
                name: "Foods");
        }
    }
}
