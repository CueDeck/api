using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ContextLib.Migrations
{
    /// <inheritdoc />
    public partial class IdConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ConfigurationsSet",
                table: "ConfigurationsSet");

            migrationBuilder.AddColumn<long>(
                name: "Id",
                table: "ConfigurationsSet",
                type: "bigint",
                nullable: false,
                defaultValue: 0L)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ConfigurationsSet",
                table: "ConfigurationsSet",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_ConfigurationsSet_IdScene",
                table: "ConfigurationsSet",
                column: "IdScene");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ConfigurationsSet",
                table: "ConfigurationsSet");

            migrationBuilder.DropIndex(
                name: "IX_ConfigurationsSet_IdScene",
                table: "ConfigurationsSet");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "ConfigurationsSet");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ConfigurationsSet",
                table: "ConfigurationsSet",
                columns: new[] { "IdScene", "IdChannel" });
        }
    }
}
