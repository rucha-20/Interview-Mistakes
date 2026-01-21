using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InterviewMistakes.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "difficulty_levels",
                columns: table => new
                {
                    pk_difficulty_level_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    display_name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_difficulty_levels", x => x.pk_difficulty_level_id);
                });

            migrationBuilder.CreateTable(
                name: "mistake_types",
                columns: table => new
                {
                    pk_mistake_type_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    display_name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mistake_types", x => x.pk_mistake_type_id);
                });

            migrationBuilder.CreateTable(
                name: "interview_mistakes",
                columns: table => new
                {
                    pk_interview_mistakes_id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    company = table.Column<string>(type: "TEXT", nullable: false),
                    interview_date = table.Column<DateTime>(type: "TEXT", nullable: true),
                    question = table.Column<string>(type: "TEXT", nullable: false),
                    your_answer = table.Column<string>(type: "TEXT", nullable: false),
                    improvement_needed = table.Column<string>(type: "TEXT", nullable: false),
                    fk_mistake_type_id = table.Column<int>(type: "INTEGER", nullable: true),
                    fk_difficulty_level_id = table.Column<int>(type: "INTEGER", nullable: true),
                    narration = table.Column<string>(type: "TEXT", nullable: false),
                    inserted_by_id = table.Column<int>(type: "INTEGER", nullable: true),
                    inserted_when = table.Column<DateTime>(type: "TEXT", nullable: true),
                    updated_by_id = table.Column<int>(type: "INTEGER", nullable: true),
                    updated_when = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_interview_mistakes", x => x.pk_interview_mistakes_id);
                    table.ForeignKey(
                        name: "FK_interview_mistakes_difficulty_levels_fk_difficulty_level_id",
                        column: x => x.fk_difficulty_level_id,
                        principalTable: "difficulty_levels",
                        principalColumn: "pk_difficulty_level_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_interview_mistakes_mistake_types_fk_mistake_type_id",
                        column: x => x.fk_mistake_type_id,
                        principalTable: "mistake_types",
                        principalColumn: "pk_mistake_type_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_interview_mistakes_fk_difficulty_level_id",
                table: "interview_mistakes",
                column: "fk_difficulty_level_id");

            migrationBuilder.CreateIndex(
                name: "IX_interview_mistakes_fk_mistake_type_id",
                table: "interview_mistakes",
                column: "fk_mistake_type_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "interview_mistakes");

            migrationBuilder.DropTable(
                name: "difficulty_levels");

            migrationBuilder.DropTable(
                name: "mistake_types");
        }
    }
}
