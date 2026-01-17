using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContextLib.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEntitiesFix : Migration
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

            migrationBuilder.DropForeignKey(
                name: "FK_SequenceScenesSet_ScenesSet_IdScene",
                table: "SequenceScenesSet");

            migrationBuilder.DropForeignKey(
                name: "FK_SequenceScenesSet_SequencesSet_IdSequence",
                table: "SequenceScenesSet");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SequenceScenesSet",
                table: "SequenceScenesSet");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ConfigurationsSet",
                table: "ConfigurationsSet");

            migrationBuilder.RenameTable(
                name: "SequenceScenesSet",
                newName: "SequenceSceneEntity");

            migrationBuilder.RenameTable(
                name: "ConfigurationsSet",
                newName: "ConfigurationEntity");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropPrimaryKey(
                name: "PK_SequenceSceneEntity",
                table: "SequenceSceneEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ConfigurationEntity",
                table: "ConfigurationEntity");

            migrationBuilder.RenameTable(
                name: "SequenceSceneEntity",
                newName: "SequenceScenesSet");

            migrationBuilder.RenameTable(
                name: "ConfigurationEntity",
                newName: "ConfigurationsSet");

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
        }
    }
}
