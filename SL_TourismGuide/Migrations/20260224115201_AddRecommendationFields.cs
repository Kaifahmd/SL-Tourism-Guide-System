using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SL_TourismGuide.Migrations
{
    /// <inheritdoc />
    public partial class AddRecommendationFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CostLevel",
                table: "Attractions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PopularityScore",
                table: "Attractions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TravelStyle",
                table: "Attractions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CostLevel",
                table: "Attractions");

            migrationBuilder.DropColumn(
                name: "PopularityScore",
                table: "Attractions");

            migrationBuilder.DropColumn(
                name: "TravelStyle",
                table: "Attractions");
        }
    }
}
