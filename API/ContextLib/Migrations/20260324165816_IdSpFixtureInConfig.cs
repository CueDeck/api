using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContextLib.Migrations
{
    /// <inheritdoc />
    public partial class IdSpFixtureInConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "IdSpectacleFixture",
                table: "ConfigurationsSet",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_ConfigurationsSet_IdSpectacleFixture",
                table: "ConfigurationsSet",
                column: "IdSpectacleFixture");

            migrationBuilder.AddForeignKey(
                name: "FK_ConfigurationsSet_SpectacleFixturesSet_IdSpectacleFixture",
                table: "ConfigurationsSet",
                column: "IdSpectacleFixture",
                principalTable: "SpectacleFixturesSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConfigurationsSet_SpectacleFixturesSet_IdSpectacleFixture",
                table: "ConfigurationsSet");

            migrationBuilder.DropIndex(
                name: "IX_ConfigurationsSet_IdSpectacleFixture",
                table: "ConfigurationsSet");

            migrationBuilder.DropColumn(
                name: "IdSpectacleFixture",
                table: "ConfigurationsSet");
        }
    }
}
