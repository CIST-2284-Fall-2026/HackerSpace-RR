using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HackerSpaceRR.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEvaluatorsTableAndManyToManyBadgesToEvaluators : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Evaluators",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Background = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evaluators", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BadgeEvaluator",
                columns: table => new
                {
                    BadgesId = table.Column<Guid>(type: "TEXT", nullable: false),
                    EvaluatorsId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BadgeEvaluator", x => new { x.BadgesId, x.EvaluatorsId });
                    table.ForeignKey(
                        name: "FK_BadgeEvaluator_Badges_BadgesId",
                        column: x => x.BadgesId,
                        principalTable: "Badges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BadgeEvaluator_Evaluators_EvaluatorsId",
                        column: x => x.EvaluatorsId,
                        principalTable: "Evaluators",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BadgeEvaluator_EvaluatorsId",
                table: "BadgeEvaluator",
                column: "EvaluatorsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BadgeEvaluator");

            migrationBuilder.DropTable(
                name: "Evaluators");
        }
    }
}
