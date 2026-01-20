using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ContextLib.Migrations
{
    /// <inheritdoc />
    public partial class AddCascadeDeleteForUserFixture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserFixtureEntity_AspNetUsers_IdUser",
                table: "UserFixtureEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_UserFixtureEntity_FixturesSet_IdFixture",
                table: "UserFixtureEntity");

            migrationBuilder.AddForeignKey(
                name: "FK_UserFixtureEntity_AspNetUsers_IdUser",
                table: "UserFixtureEntity",
                column: "IdUser",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserFixtureEntity_FixturesSet_IdFixture",
                table: "UserFixtureEntity",
                column: "IdFixture",
                principalTable: "FixturesSet",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserFixtureEntity_AspNetUsers_IdUser",
                table: "UserFixtureEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_UserFixtureEntity_FixturesSet_IdFixture",
                table: "UserFixtureEntity");

            migrationBuilder.AddForeignKey(
                name: "FK_UserFixtureEntity_AspNetUsers_IdUser",
                table: "UserFixtureEntity",
                column: "IdUser",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserFixtureEntity_FixturesSet_IdFixture",
                table: "UserFixtureEntity",
                column: "IdFixture",
                principalTable: "FixturesSet",
                principalColumn: "Id");
        }
    }
}
