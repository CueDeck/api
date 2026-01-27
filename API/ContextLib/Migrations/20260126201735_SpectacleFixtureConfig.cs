using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContextLib.Migrations
{
    /// <inheritdoc />
    public partial class SpectacleFixtureConfig : Migration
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

            migrationBuilder.DropPrimaryKey(
                name: "PK_SpectacleFixtureConfigurationEntity",
                table: "SpectacleFixtureConfigurationEntity");

            migrationBuilder.RenameTable(
                name: "SpectacleFixtureConfigurationEntity",
                newName: "SpectacleFixtureConfigurationsSet");

            migrationBuilder.RenameIndex(
                name: "IX_SpectacleFixtureConfigurationEntity_IdChannel",
                table: "SpectacleFixtureConfigurationsSet",
                newName: "IX_SpectacleFixtureConfigurationsSet_IdChannel");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SpectacleFixtureConfigurationsSet",
                table: "SpectacleFixtureConfigurationsSet",
                columns: new[] { "IdSpectacleFixture", "IdChannel" });

            migrationBuilder.AddForeignKey(
                name: "FK_SpectacleFixtureConfigurationsSet_ChannelsSet_IdChannel",
                table: "SpectacleFixtureConfigurationsSet",
                column: "IdChannel",
                principalTable: "ChannelsSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SpectacleFixtureConfigurationsSet_SpectacleFixturesSet_IdSp~",
                table: "SpectacleFixtureConfigurationsSet",
                column: "IdSpectacleFixture",
                principalTable: "SpectacleFixturesSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SpectacleFixtureConfigurationsSet_ChannelsSet_IdChannel",
                table: "SpectacleFixtureConfigurationsSet");

            migrationBuilder.DropForeignKey(
                name: "FK_SpectacleFixtureConfigurationsSet_SpectacleFixturesSet_IdSp~",
                table: "SpectacleFixtureConfigurationsSet");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SpectacleFixtureConfigurationsSet",
                table: "SpectacleFixtureConfigurationsSet");

            migrationBuilder.RenameTable(
                name: "SpectacleFixtureConfigurationsSet",
                newName: "SpectacleFixtureConfigurationEntity");

            migrationBuilder.RenameIndex(
                name: "IX_SpectacleFixtureConfigurationsSet_IdChannel",
                table: "SpectacleFixtureConfigurationEntity",
                newName: "IX_SpectacleFixtureConfigurationEntity_IdChannel");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SpectacleFixtureConfigurationEntity",
                table: "SpectacleFixtureConfigurationEntity",
                columns: new[] { "IdSpectacleFixture", "IdChannel" });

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
    }
}
