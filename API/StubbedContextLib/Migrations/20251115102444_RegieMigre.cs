using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StubbedContextLib.Migrations
{
    /// <inheritdoc />
    public partial class RegieMigre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FixtureSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Reference = table.Column<string>(type: "TEXT", nullable: false),
                    Manufacturer = table.Column<string>(type: "TEXT", nullable: false),
                    StartingAddress = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FixtureSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SceneSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Duree = table.Column<int>(type: "INTEGER", nullable: false),
                    FadeIN = table.Column<int>(type: "INTEGER", nullable: false),
                    FadeOUT = table.Column<int>(type: "INTEGER", nullable: false),
                    Intensity = table.Column<int>(type: "INTEGER", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SceneSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SequencesSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    DateCreation = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    DateLastModif = table.Column<DateOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SequencesSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UsersSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", nullable: false),
                    Password = table.Column<string>(type: "TEXT", nullable: false),
                    IsAdmin = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsersSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChannelSet",
                columns: table => new
                {
                    FixtureId = table.Column<long>(type: "INTEGER", nullable: false),
                    NumChannel = table.Column<int>(type: "INTEGER", nullable: false),
                    Value = table.Column<int>(type: "INTEGER", nullable: false),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    Technical = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChannelSet", x => new { x.FixtureId, x.NumChannel });
                    table.ForeignKey(
                        name: "FK_ChannelSet_FixtureSet_FixtureId",
                        column: x => x.FixtureId,
                        principalTable: "FixtureSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SceneSequenceEntity",
                columns: table => new
                {
                    SceneId = table.Column<long>(type: "INTEGER", nullable: false),
                    SequenceId = table.Column<long>(type: "INTEGER", nullable: false),
                    Position = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SceneSequenceEntity", x => new { x.SceneId, x.SequenceId });
                    table.ForeignKey(
                        name: "FK_SceneSequenceEntity_SceneSet_SceneId",
                        column: x => x.SceneId,
                        principalTable: "SceneSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SceneSequenceEntity_SequencesSet_SequenceId",
                        column: x => x.SequenceId,
                        principalTable: "SequencesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserFixtureEntity",
                columns: table => new
                {
                    FixturesId = table.Column<long>(type: "INTEGER", nullable: false),
                    UsersId = table.Column<long>(type: "INTEGER", nullable: false),
                    UserId = table.Column<long>(type: "INTEGER", nullable: false),
                    FixtureId = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserFixtureEntity", x => new { x.FixturesId, x.UsersId });
                    table.ForeignKey(
                        name: "FK_UserFixtureEntity_FixtureSet_FixturesId",
                        column: x => x.FixturesId,
                        principalTable: "FixtureSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserFixtureEntity_UsersSet_UsersId",
                        column: x => x.UsersId,
                        principalTable: "UsersSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserSceneEntity",
                columns: table => new
                {
                    ScenesId = table.Column<long>(type: "INTEGER", nullable: false),
                    UsersId = table.Column<long>(type: "INTEGER", nullable: false),
                    UserId = table.Column<long>(type: "INTEGER", nullable: false),
                    SceneId = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSceneEntity", x => new { x.ScenesId, x.UsersId });
                    table.ForeignKey(
                        name: "FK_UserSceneEntity_SceneSet_ScenesId",
                        column: x => x.ScenesId,
                        principalTable: "SceneSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserSceneEntity_UsersSet_UsersId",
                        column: x => x.UsersId,
                        principalTable: "UsersSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserSequenceEntity",
                columns: table => new
                {
                    SequencesId = table.Column<long>(type: "INTEGER", nullable: false),
                    UsersId = table.Column<long>(type: "INTEGER", nullable: false),
                    UserId = table.Column<long>(type: "INTEGER", nullable: false),
                    SequenceId = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSequenceEntity", x => new { x.SequencesId, x.UsersId });
                    table.ForeignKey(
                        name: "FK_UserSequenceEntity_SequencesSet_SequencesId",
                        column: x => x.SequencesId,
                        principalTable: "SequencesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserSequenceEntity_UsersSet_UsersId",
                        column: x => x.UsersId,
                        principalTable: "UsersSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConfigEntity",
                columns: table => new
                {
                    SceneId = table.Column<long>(type: "INTEGER", nullable: false),
                    NumChannel = table.Column<int>(type: "INTEGER", nullable: false),
                    FixtureId = table.Column<long>(type: "INTEGER", nullable: false),
                    Value = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfigEntity", x => new { x.SceneId, x.FixtureId, x.NumChannel });
                    table.ForeignKey(
                        name: "FK_ConfigEntity_ChannelSet_FixtureId_NumChannel",
                        columns: x => new { x.FixtureId, x.NumChannel },
                        principalTable: "ChannelSet",
                        principalColumns: new[] { "FixtureId", "NumChannel" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConfigEntity_SceneSet_SceneId",
                        column: x => x.SceneId,
                        principalTable: "SceneSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "FixtureSet",
                columns: new[] { "Id", "Manufacturer", "Name", "Reference", "StartingAddress" },
                values: new object[,]
                {
                    { 101L, "LightCo", "Moving Head A", "MH150", 1 },
                    { 102L, "ColorCorp", "LED Wash B", "LW-RGB", 16 }
                });

            migrationBuilder.InsertData(
                table: "SceneSet",
                columns: new[] { "Id", "Date", "Duree", "FadeIN", "FadeOUT", "Intensity", "Name" },
                values: new object[,]
                {
                    { 10L, new DateTime(2025, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 5000, 1000, 500, 255, "Scene Lumière MAX" },
                    { 11L, new DateTime(2025, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 3000, 500, 500, 150, "Scene Ambiance Bleu" }
                });

            migrationBuilder.InsertData(
                table: "SequencesSet",
                columns: new[] { "Id", "DateCreation", "DateLastModif", "Name" },
                values: new object[,]
                {
                    { 1L, new DateOnly(2025, 1, 21), new DateOnly(2025, 1, 21), "Sequence Intro Spectacle" },
                    { 2L, new DateOnly(2025, 1, 21), new DateOnly(2025, 1, 21), "Sequence Final Noir" }
                });

            migrationBuilder.InsertData(
                table: "UsersSet",
                columns: new[] { "Id", "Email", "IsAdmin", "Password", "UserName" },
                values: new object[,]
                {
                    { 1L, "admin@regie.com", true, "hashed_admin_password", "AdminUser" },
                    { 2L, "tech@regie.com", false, "hashed_tech_password", "TechUser" }
                });

            migrationBuilder.InsertData(
                table: "ChannelSet",
                columns: new[] { "FixtureId", "NumChannel", "Technical", "Type", "Value" },
                values: new object[,]
                {
                    { 101L, 1, false, 0, 0 },
                    { 101L, 2, false, 1, 0 },
                    { 101L, 3, false, 2, 0 },
                    { 102L, 1, false, 0, 0 },
                    { 102L, 2, false, 1, 0 },
                    { 102L, 3, false, 2, 0 }
                });

            migrationBuilder.InsertData(
                table: "SceneSequenceEntity",
                columns: new[] { "SceneId", "SequenceId", "Position" },
                values: new object[,]
                {
                    { 10L, 1L, 1 },
                    { 11L, 1L, 2 }
                });

            migrationBuilder.InsertData(
                table: "ConfigEntity",
                columns: new[] { "FixtureId", "NumChannel", "SceneId", "Value" },
                values: new object[,]
                {
                    { 101L, 1, 10L, 255 },
                    { 101L, 2, 10L, 255 },
                    { 101L, 3, 10L, 255 },
                    { 102L, 1, 10L, 255 },
                    { 102L, 2, 10L, 255 },
                    { 102L, 3, 10L, 255 },
                    { 101L, 1, 11L, 0 },
                    { 101L, 2, 11L, 0 },
                    { 101L, 3, 11L, 255 },
                    { 102L, 1, 11L, 0 },
                    { 102L, 2, 11L, 0 },
                    { 102L, 3, 11L, 255 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConfigEntity_FixtureId_NumChannel",
                table: "ConfigEntity",
                columns: new[] { "FixtureId", "NumChannel" });

            migrationBuilder.CreateIndex(
                name: "IX_SceneSequenceEntity_SequenceId",
                table: "SceneSequenceEntity",
                column: "SequenceId");

            migrationBuilder.CreateIndex(
                name: "IX_UserFixtureEntity_UsersId",
                table: "UserFixtureEntity",
                column: "UsersId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSceneEntity_UsersId",
                table: "UserSceneEntity",
                column: "UsersId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSequenceEntity_UsersId",
                table: "UserSequenceEntity",
                column: "UsersId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfigEntity");

            migrationBuilder.DropTable(
                name: "SceneSequenceEntity");

            migrationBuilder.DropTable(
                name: "UserFixtureEntity");

            migrationBuilder.DropTable(
                name: "UserSceneEntity");

            migrationBuilder.DropTable(
                name: "UserSequenceEntity");

            migrationBuilder.DropTable(
                name: "ChannelSet");

            migrationBuilder.DropTable(
                name: "SceneSet");

            migrationBuilder.DropTable(
                name: "SequencesSet");

            migrationBuilder.DropTable(
                name: "UsersSet");

            migrationBuilder.DropTable(
                name: "FixtureSet");
        }
    }
}
