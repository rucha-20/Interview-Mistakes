using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InterviewMistakes.Migrations
{
    /// <inheritdoc />
    public partial class SeedDifficultyLevelDataMigration1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "difficulty_levels",
                columns: new[] { "pk_difficulty_level_id", "display_name" },
                values: new object[,]
                {
                    { 1, "Easy" },
                    { 2, "Medium" },
                    { 3, "Difficult" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "difficulty_levels",
                keyColumn: "pk_difficulty_level_id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "difficulty_levels",
                keyColumn: "pk_difficulty_level_id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "difficulty_levels",
                keyColumn: "pk_difficulty_level_id",
                keyValue: 3);
        }
    }
}
