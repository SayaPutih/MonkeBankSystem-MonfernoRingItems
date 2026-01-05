using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MonfernoRingItems.Migrations
{
    /// <inheritdoc />
    public partial class addingfoodtodatabase2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FoodIngredientUsage_FoodIngredients_foodIngredientId",
                table: "FoodIngredientUsage");

            migrationBuilder.DropForeignKey(
                name: "FK_FoodIngredientUsage_Foods_foodId",
                table: "FoodIngredientUsage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FoodIngredientUsage",
                table: "FoodIngredientUsage");

            migrationBuilder.RenameTable(
                name: "FoodIngredientUsage",
                newName: "FoodIngredientsUsage");

            migrationBuilder.RenameIndex(
                name: "IX_FoodIngredientUsage_foodIngredientId",
                table: "FoodIngredientsUsage",
                newName: "IX_FoodIngredientsUsage_foodIngredientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FoodIngredientsUsage",
                table: "FoodIngredientsUsage",
                columns: new[] { "foodId", "foodIngredientId" });

            migrationBuilder.AddForeignKey(
                name: "FK_FoodIngredientsUsage_FoodIngredients_foodIngredientId",
                table: "FoodIngredientsUsage",
                column: "foodIngredientId",
                principalTable: "FoodIngredients",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FoodIngredientsUsage_Foods_foodId",
                table: "FoodIngredientsUsage",
                column: "foodId",
                principalTable: "Foods",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FoodIngredientsUsage_FoodIngredients_foodIngredientId",
                table: "FoodIngredientsUsage");

            migrationBuilder.DropForeignKey(
                name: "FK_FoodIngredientsUsage_Foods_foodId",
                table: "FoodIngredientsUsage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FoodIngredientsUsage",
                table: "FoodIngredientsUsage");

            migrationBuilder.RenameTable(
                name: "FoodIngredientsUsage",
                newName: "FoodIngredientUsage");

            migrationBuilder.RenameIndex(
                name: "IX_FoodIngredientsUsage_foodIngredientId",
                table: "FoodIngredientUsage",
                newName: "IX_FoodIngredientUsage_foodIngredientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FoodIngredientUsage",
                table: "FoodIngredientUsage",
                columns: new[] { "foodId", "foodIngredientId" });

            migrationBuilder.AddForeignKey(
                name: "FK_FoodIngredientUsage_FoodIngredients_foodIngredientId",
                table: "FoodIngredientUsage",
                column: "foodIngredientId",
                principalTable: "FoodIngredients",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FoodIngredientUsage_Foods_foodId",
                table: "FoodIngredientUsage",
                column: "foodId",
                principalTable: "Foods",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
