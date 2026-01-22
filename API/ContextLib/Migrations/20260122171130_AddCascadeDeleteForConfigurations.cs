using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContextLib.Migrations
{
    /// <inheritdoc />
    public partial class AddCascadeDeleteForConfigurations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConfigurationsSet_ChannelsSet_IdChannel",
                table: "ConfigurationsSet");

            migrationBuilder.DropForeignKey(
                name: "FK_ConfigurationsSet_ScenesSet_IdScene",
                table: "ConfigurationsSet");

            migrationBuilder.AddForeignKey(
                name: "FK_ConfigurationsSet_ChannelsSet_IdChannel",
                table: "ConfigurationsSet",
                column: "IdChannel",
                principalTable: "ChannelsSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ConfigurationsSet_ScenesSet_IdScene",
                table: "ConfigurationsSet",
                column: "IdScene",
                principalTable: "ScenesSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConfigurationsSet_ChannelsSet_IdChannel",
                table: "ConfigurationsSet");

            migrationBuilder.DropForeignKey(
                name: "FK_ConfigurationsSet_ScenesSet_IdScene",
                table: "ConfigurationsSet");

            migrationBuilder.AddForeignKey(
                name: "FK_ConfigurationsSet_ChannelsSet_IdChannel",
                table: "ConfigurationsSet",
                column: "IdChannel",
                principalTable: "ChannelsSet",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConfigurationsSet_ScenesSet_IdScene",
                table: "ConfigurationsSet",
                column: "IdScene",
                principalTable: "ScenesSet",
                principalColumn: "Id");
        }
    }
}
