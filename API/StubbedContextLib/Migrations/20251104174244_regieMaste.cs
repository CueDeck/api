using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StubbedContextLib.Migrations
{
    /// <inheritdoc />
    public partial class regieMaste : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SequencesSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DateLastModif = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SequencesSet", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "SequencesSet",
                columns: new[] { "Id", "DateCreation", "DateLastModif", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 4, 18, 42, 44, 387, DateTimeKind.Local).AddTicks(2002), new DateTime(2025, 11, 4, 18, 42, 44, 388, DateTimeKind.Local).AddTicks(8740), "sequence1" },
                    { 2, new DateTime(2025, 11, 4, 18, 42, 44, 388, DateTimeKind.Local).AddTicks(8886), new DateTime(2025, 11, 4, 18, 42, 44, 388, DateTimeKind.Local).AddTicks(8890), "sequence2" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SequencesSet");
        }
    }
}
