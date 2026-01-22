using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContextLib.Migrations
{
    /// <inheritdoc />
    public partial class CascadeSpectacleFixtureConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SpectacleFixtureConfigurationEntity_ChannelsSet_IdChannel",
                table: "SpectacleFixtureConfigurationEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_SpectacleFixtureConfigurationEntity_SpectacleFixturesSet_Id~",
                table: "SpectacleFixtureConfigurationEntity");

            migrationBuilder.AddForeignKey(
                name: "FK_SpectacleFixtureConfigurationEntity_ChannelsSet_IdChannel",
                table: "SpectacleFixtureConfigurationEntity",
                column: "IdChannel",
                principalTable: "ChannelsSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SpectacleFixtureConfigurationEntity_SpectacleFixturesSet_Id~",
                table: "SpectacleFixtureConfigurationEntity",
                column: "IdSpectacleFixture",
                principalTable: "SpectacleFixturesSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SpectacleFixtureConfigurationEntity_ChannelsSet_IdChannel",
                table: "SpectacleFixtureConfigurationEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_SpectacleFixtureConfigurationEntity_SpectacleFixturesSet_Id~",
                table: "SpectacleFixtureConfigurationEntity");

            migrationBuilder.AddForeignKey(
                name: "FK_SpectacleFixtureConfigurationEntity_ChannelsSet_IdChannel",
                table: "SpectacleFixtureConfigurationEntity",
                column: "IdChannel",
                principalTable: "ChannelsSet",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SpectacleFixtureConfigurationEntity_SpectacleFixturesSet_Id~",
                table: "SpectacleFixtureConfigurationEntity",
                column: "IdSpectacleFixture",
                principalTable: "SpectacleFixturesSet",
                principalColumn: "Id");
        }
    }
}
