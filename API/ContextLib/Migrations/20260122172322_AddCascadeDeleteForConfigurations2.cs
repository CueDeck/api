using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContextLib.Migrations
{
    /// <inheritdoc />
    public partial class AddCascadeDeleteForConfigurations2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SceneSpectacleFixtureEntity_ScenesSet_IdScene",
                table: "SceneSpectacleFixtureEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_SceneSpectacleFixtureEntity_SpectacleFixturesSet_IdSpectacl~",
                table: "SceneSpectacleFixtureEntity");

            migrationBuilder.AddForeignKey(
                name: "FK_SceneSpectacleFixtureEntity_ScenesSet_IdScene",
                table: "SceneSpectacleFixtureEntity",
                column: "IdScene",
                principalTable: "ScenesSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SceneSpectacleFixtureEntity_SpectacleFixturesSet_IdSpectacl~",
                table: "SceneSpectacleFixtureEntity",
                column: "IdSpectacleFixture",
                principalTable: "SpectacleFixturesSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SceneSpectacleFixtureEntity_ScenesSet_IdScene",
                table: "SceneSpectacleFixtureEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_SceneSpectacleFixtureEntity_SpectacleFixturesSet_IdSpectacl~",
                table: "SceneSpectacleFixtureEntity");

            migrationBuilder.AddForeignKey(
                name: "FK_SceneSpectacleFixtureEntity_ScenesSet_IdScene",
                table: "SceneSpectacleFixtureEntity",
                column: "IdScene",
                principalTable: "ScenesSet",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SceneSpectacleFixtureEntity_SpectacleFixturesSet_IdSpectacl~",
                table: "SceneSpectacleFixtureEntity",
                column: "IdSpectacleFixture",
                principalTable: "SpectacleFixturesSet",
                principalColumn: "Id");
        }
    }
}
