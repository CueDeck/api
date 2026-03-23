using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContextLib.Migrations
{
    /// <inheritdoc />
    public partial class AddCascadeDeleteForSequenceScene : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SequenceScenesSet_ScenesSet_IdScene",
                table: "SequenceScenesSet");

            migrationBuilder.AddForeignKey(
                name: "FK_SequenceScenesSet_ScenesSet_IdScene",
                table: "SequenceScenesSet",
                column: "IdScene",
                principalTable: "ScenesSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SequenceScenesSet_ScenesSet_IdScene",
                table: "SequenceScenesSet");

            migrationBuilder.AddForeignKey(
                name: "FK_SequenceScenesSet_ScenesSet_IdScene",
                table: "SequenceScenesSet",
                column: "IdScene",
                principalTable: "ScenesSet",
                principalColumn: "Id");
        }
    }
}
