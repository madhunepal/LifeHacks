using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LifeHacks.Migrations
{
    /// <inheritdoc />
    public partial class AddFoodPrepModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                name: "MealName",
                table: "BaseActivities",
                type: "TEXT",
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                name: "MealName",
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
        }
    }
}
