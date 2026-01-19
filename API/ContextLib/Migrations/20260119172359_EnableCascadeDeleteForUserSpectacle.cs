using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContextLib.Migrations
{
    /// <inheritdoc />
    public partial class EnableCascadeDeleteForUserSpectacle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConfigurationEntity_ChannelsSet_IdChannel",
                table: "ConfigurationEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_ConfigurationEntity_ScenesSet_IdScene",
                table: "ConfigurationEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_SequenceSceneEntity_ScenesSet_IdScene",
                table: "SequenceSceneEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_SequenceSceneEntity_SequencesSet_IdSequence",
                table: "SequenceSceneEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_SequenceSpectacleEntity_SequencesSet_IdSequence",
                table: "SequenceSpectacleEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_SequenceSpectacleEntity_SpectaclesSet_IdSpectacle",
                table: "SequenceSpectacleEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_UserSpectacleEntity_AspNetUsers_IdUser",
                table: "UserSpectacleEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_UserSpectacleEntity_SpectaclesSet_IdSpectacle",
                table: "UserSpectacleEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SequenceSpectacleEntity",
                table: "SequenceSpectacleEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SequenceSceneEntity",
                table: "SequenceSceneEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ConfigurationEntity",
                table: "ConfigurationEntity");

            migrationBuilder.RenameTable(
                name: "SequenceSpectacleEntity",
                newName: "SequenceSpectaclesSet");

            migrationBuilder.RenameTable(
                name: "SequenceSceneEntity",
                newName: "SequenceScenesSet");

            migrationBuilder.RenameTable(
                name: "ConfigurationEntity",
                newName: "ConfigurationsSet");

            migrationBuilder.RenameIndex(
                name: "IX_SequenceSpectacleEntity_IdSpectacle",
                table: "SequenceSpectaclesSet",
                newName: "IX_SequenceSpectaclesSet_IdSpectacle");

            migrationBuilder.RenameIndex(
                name: "IX_SequenceSpectacleEntity_IdSequence",
                table: "SequenceSpectaclesSet",
                newName: "IX_SequenceSpectaclesSet_IdSequence");

            migrationBuilder.RenameIndex(
                name: "IX_SequenceSceneEntity_IdSequence",
                table: "SequenceScenesSet",
                newName: "IX_SequenceScenesSet_IdSequence");

            migrationBuilder.RenameIndex(
                name: "IX_SequenceSceneEntity_IdScene",
                table: "SequenceScenesSet",
                newName: "IX_SequenceScenesSet_IdScene");

            migrationBuilder.RenameIndex(
                name: "IX_ConfigurationEntity_IdChannel",
                table: "ConfigurationsSet",
                newName: "IX_ConfigurationsSet_IdChannel");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SequenceSpectaclesSet",
                table: "SequenceSpectaclesSet",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SequenceScenesSet",
                table: "SequenceScenesSet",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ConfigurationsSet",
                table: "ConfigurationsSet",
                columns: new[] { "IdScene", "IdChannel" });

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

            migrationBuilder.AddForeignKey(
                name: "FK_SequenceScenesSet_ScenesSet_IdScene",
                table: "SequenceScenesSet",
                column: "IdScene",
                principalTable: "ScenesSet",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SequenceScenesSet_SequencesSet_IdSequence",
                table: "SequenceScenesSet",
                column: "IdSequence",
                principalTable: "SequencesSet",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SequenceSpectaclesSet_SequencesSet_IdSequence",
                table: "SequenceSpectaclesSet",
                column: "IdSequence",
                principalTable: "SequencesSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SequenceSpectaclesSet_SpectaclesSet_IdSpectacle",
                table: "SequenceSpectaclesSet",
                column: "IdSpectacle",
                principalTable: "SpectaclesSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserSpectacleEntity_AspNetUsers_IdUser",
                table: "UserSpectacleEntity",
                column: "IdUser",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserSpectacleEntity_SpectaclesSet_IdSpectacle",
                table: "UserSpectacleEntity",
                column: "IdSpectacle",
                principalTable: "SpectaclesSet",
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

            migrationBuilder.DropForeignKey(
                name: "FK_SequenceScenesSet_ScenesSet_IdScene",
                table: "SequenceScenesSet");

            migrationBuilder.DropForeignKey(
                name: "FK_SequenceScenesSet_SequencesSet_IdSequence",
                table: "SequenceScenesSet");

            migrationBuilder.DropForeignKey(
                name: "FK_SequenceSpectaclesSet_SequencesSet_IdSequence",
                table: "SequenceSpectaclesSet");

            migrationBuilder.DropForeignKey(
                name: "FK_SequenceSpectaclesSet_SpectaclesSet_IdSpectacle",
                table: "SequenceSpectaclesSet");

            migrationBuilder.DropForeignKey(
                name: "FK_UserSpectacleEntity_AspNetUsers_IdUser",
                table: "UserSpectacleEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_UserSpectacleEntity_SpectaclesSet_IdSpectacle",
                table: "UserSpectacleEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SequenceSpectaclesSet",
                table: "SequenceSpectaclesSet");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SequenceScenesSet",
                table: "SequenceScenesSet");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ConfigurationsSet",
                table: "ConfigurationsSet");

            migrationBuilder.RenameTable(
                name: "SequenceSpectaclesSet",
                newName: "SequenceSpectacleEntity");

            migrationBuilder.RenameTable(
                name: "SequenceScenesSet",
                newName: "SequenceSceneEntity");

            migrationBuilder.RenameTable(
                name: "ConfigurationsSet",
                newName: "ConfigurationEntity");

            migrationBuilder.RenameIndex(
                name: "IX_SequenceSpectaclesSet_IdSpectacle",
                table: "SequenceSpectacleEntity",
                newName: "IX_SequenceSpectacleEntity_IdSpectacle");

            migrationBuilder.RenameIndex(
                name: "IX_SequenceSpectaclesSet_IdSequence",
                table: "SequenceSpectacleEntity",
                newName: "IX_SequenceSpectacleEntity_IdSequence");

            migrationBuilder.RenameIndex(
                name: "IX_SequenceScenesSet_IdSequence",
                table: "SequenceSceneEntity",
                newName: "IX_SequenceSceneEntity_IdSequence");

            migrationBuilder.RenameIndex(
                name: "IX_SequenceScenesSet_IdScene",
                table: "SequenceSceneEntity",
                newName: "IX_SequenceSceneEntity_IdScene");

            migrationBuilder.RenameIndex(
                name: "IX_ConfigurationsSet_IdChannel",
                table: "ConfigurationEntity",
                newName: "IX_ConfigurationEntity_IdChannel");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SequenceSpectacleEntity",
                table: "SequenceSpectacleEntity",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SequenceSceneEntity",
                table: "SequenceSceneEntity",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ConfigurationEntity",
                table: "ConfigurationEntity",
                columns: new[] { "IdScene", "IdChannel" });

            migrationBuilder.AddForeignKey(
                name: "FK_ConfigurationEntity_ChannelsSet_IdChannel",
                table: "ConfigurationEntity",
                column: "IdChannel",
                principalTable: "ChannelsSet",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConfigurationEntity_ScenesSet_IdScene",
                table: "ConfigurationEntity",
                column: "IdScene",
                principalTable: "ScenesSet",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SequenceSceneEntity_ScenesSet_IdScene",
                table: "SequenceSceneEntity",
                column: "IdScene",
                principalTable: "ScenesSet",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SequenceSceneEntity_SequencesSet_IdSequence",
                table: "SequenceSceneEntity",
                column: "IdSequence",
                principalTable: "SequencesSet",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SequenceSpectacleEntity_SequencesSet_IdSequence",
                table: "SequenceSpectacleEntity",
                column: "IdSequence",
                principalTable: "SequencesSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SequenceSpectacleEntity_SpectaclesSet_IdSpectacle",
                table: "SequenceSpectacleEntity",
                column: "IdSpectacle",
                principalTable: "SpectaclesSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserSpectacleEntity_AspNetUsers_IdUser",
                table: "UserSpectacleEntity",
                column: "IdUser",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserSpectacleEntity_SpectaclesSet_IdSpectacle",
                table: "UserSpectacleEntity",
                column: "IdSpectacle",
                principalTable: "SpectaclesSet",
                principalColumn: "Id");
        }
    }
}
