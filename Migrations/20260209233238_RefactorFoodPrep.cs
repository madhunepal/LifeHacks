using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LifeHacks.Migrations
{
    /// <inheritdoc />
    public partial class RefactorFoodPrep : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Carbs",
                table: "BaseActivities");

            migrationBuilder.DropColumn(
                name: "Fat",
                table: "BaseActivities");

            migrationBuilder.DropColumn(
                name: "Fiber",
                table: "BaseActivities");

            migrationBuilder.DropColumn(
                name: "Minerals",
                table: "BaseActivities");

            migrationBuilder.DropColumn(
                name: "Protein",
                table: "BaseActivities");

            migrationBuilder.DropColumn(
                name: "Recipe_Ingredients",
                table: "BaseActivities");

            migrationBuilder.DropColumn(
                name: "Vitamins",
                table: "BaseActivities");

            migrationBuilder.CreateTable(
                name: "Ingredients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Protein = table.Column<double>(type: "REAL", nullable: false),
                    Carbs = table.Column<double>(type: "REAL", nullable: false),
                    Fat = table.Column<double>(type: "REAL", nullable: false),
                    Fiber = table.Column<double>(type: "REAL", nullable: false),
                    Vitamins = table.Column<string>(type: "TEXT", nullable: false),
                    Minerals = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MealIngredients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FoodPrepId = table.Column<int>(type: "INTEGER", nullable: false),
                    IngredientId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MealIngredients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MealIngredients_BaseActivities_FoodPrepId",
                        column: x => x.FoodPrepId,
                        principalTable: "BaseActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MealIngredients_Ingredients_IngredientId",
                        column: x => x.IngredientId,
                        principalTable: "Ingredients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MealIngredients_FoodPrepId",
                table: "MealIngredients",
                column: "FoodPrepId");

            migrationBuilder.CreateIndex(
                name: "IX_MealIngredients_IngredientId",
                table: "MealIngredients",
                column: "IngredientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MealIngredients");

            migrationBuilder.DropTable(
                name: "Ingredients");

            migrationBuilder.AddColumn<double>(
                name: "Carbs",
                table: "BaseActivities",
                type: "REAL",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Fat",
                table: "BaseActivities",
                type: "REAL",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Fiber",
                table: "BaseActivities",
                type: "REAL",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Minerals",
                table: "BaseActivities",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Protein",
                table: "BaseActivities",
                type: "REAL",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Recipe_Ingredients",
                table: "BaseActivities",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Vitamins",
                table: "BaseActivities",
                type: "TEXT",
                nullable: true);
        }
    }
}
