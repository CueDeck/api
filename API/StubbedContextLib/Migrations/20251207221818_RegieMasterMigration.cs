using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StubbedContextLib.Migrations
{
    /// <inheritdoc />
    public partial class RegieMasterMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FixturesSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Manufacturer = table.Column<string>(type: "TEXT", nullable: false),
                    Reference = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FixturesSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SpectaclesSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpectaclesSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UsersSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    Username = table.Column<string>(type: "TEXT", nullable: false),
                    Password = table.Column<string>(type: "TEXT", nullable: false),
                    IsAdmin = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsersSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ModesSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    IdFixture = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModesSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModesSet_FixturesSet_IdFixture",
                        column: x => x.IdFixture,
                        principalTable: "FixturesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ScenesSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Time = table.Column<int>(type: "INTEGER", nullable: false),
                    FadeIn = table.Column<int>(type: "INTEGER", nullable: false),
                    FadeOut = table.Column<int>(type: "INTEGER", nullable: false),
                    Intensity = table.Column<int>(type: "INTEGER", nullable: false),
                    Date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    IdSpectacle = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScenesSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScenesSet_SpectaclesSet_IdSpectacle",
                        column: x => x.IdSpectacle,
                        principalTable: "SpectaclesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SequencesSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    DateCreation = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    DateLastModification = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    IdSpectacle = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SequencesSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SequencesSet_SpectaclesSet_IdSpectacle",
                        column: x => x.IdSpectacle,
                        principalTable: "SpectaclesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserFixtureEntity",
                columns: table => new
                {
                    IdUser = table.Column<long>(type: "INTEGER", nullable: false),
                    IdFixture = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserFixtureEntity", x => new { x.IdUser, x.IdFixture });
                    table.ForeignKey(
                        name: "FK_UserFixtureEntity_FixturesSet_IdFixture",
                        column: x => x.IdFixture,
                        principalTable: "FixturesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserFixtureEntity_UsersSet_IdUser",
                        column: x => x.IdUser,
                        principalTable: "UsersSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserSpectacleEntity",
                columns: table => new
                {
                    IdUser = table.Column<long>(type: "INTEGER", nullable: false),
                    IdSpectacle = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSpectacleEntity", x => new { x.IdUser, x.IdSpectacle });
                    table.ForeignKey(
                        name: "FK_UserSpectacleEntity_SpectaclesSet_IdSpectacle",
                        column: x => x.IdSpectacle,
                        principalTable: "SpectaclesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserSpectacleEntity_UsersSet_IdUser",
                        column: x => x.IdUser,
                        principalTable: "UsersSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChannelsSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    IsTechnical = table.Column<bool>(type: "INTEGER", nullable: false),
                    NumChannel = table.Column<int>(type: "INTEGER", nullable: false),
                    IdMode = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChannelsSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChannelsSet_ModesSet_IdMode",
                        column: x => x.IdMode,
                        principalTable: "ModesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpectacleFixturesSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Address = table.Column<int>(type: "INTEGER", nullable: false),
                    IdSpectacle = table.Column<long>(type: "INTEGER", nullable: false),
                    IdMode = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpectacleFixturesSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpectacleFixturesSet_ModesSet_IdMode",
                        column: x => x.IdMode,
                        principalTable: "ModesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SpectacleFixturesSet_SpectaclesSet_IdSpectacle",
                        column: x => x.IdSpectacle,
                        principalTable: "SpectaclesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SequenceSceneEntity",
                columns: table => new
                {
                    IdSequence = table.Column<long>(type: "INTEGER", nullable: false),
                    IdScene = table.Column<long>(type: "INTEGER", nullable: false),
                    Classify = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SequenceSceneEntity", x => new { x.IdSequence, x.IdScene });
                    table.ForeignKey(
                        name: "FK_SequenceSceneEntity_ScenesSet_IdScene",
                        column: x => x.IdScene,
                        principalTable: "ScenesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SequenceSceneEntity_SequencesSet_IdSequence",
                        column: x => x.IdSequence,
                        principalTable: "SequencesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConfigurationEntity",
                columns: table => new
                {
                    IdScene = table.Column<long>(type: "INTEGER", nullable: false),
                    IdChannel = table.Column<long>(type: "INTEGER", nullable: false),
                    Value = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfigurationEntity", x => new { x.IdScene, x.IdChannel });
                    table.ForeignKey(
                        name: "FK_ConfigurationEntity_ChannelsSet_IdChannel",
                        column: x => x.IdChannel,
                        principalTable: "ChannelsSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConfigurationEntity_ScenesSet_IdScene",
                        column: x => x.IdScene,
                        principalTable: "ScenesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SceneSpectacleFixtureEntity",
                columns: table => new
                {
                    IdSpectacleFixture = table.Column<long>(type: "INTEGER", nullable: false),
                    IdScene = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SceneSpectacleFixtureEntity", x => new { x.IdScene, x.IdSpectacleFixture });
                    table.ForeignKey(
                        name: "FK_SceneSpectacleFixtureEntity_ScenesSet_IdScene",
                        column: x => x.IdScene,
                        principalTable: "ScenesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SceneSpectacleFixtureEntity_SpectacleFixturesSet_IdSpectacleFixture",
                        column: x => x.IdSpectacleFixture,
                        principalTable: "SpectacleFixturesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "FixturesSet",
                columns: new[] { "Id", "Manufacturer", "Name", "Reference" },
                values: new object[,]
                {
                    { 1L, "BeamCo", "Wash 200", "BW-200" },
                    { 2L, "LightWorks", "Spot 150", "SP-150" }
                });

            migrationBuilder.InsertData(
                table: "SpectaclesSet",
                columns: new[] { "Id", "Name" },
                values: new object[] { 1L, "Demo Show" });

            migrationBuilder.InsertData(
                table: "UsersSet",
                columns: new[] { "Id", "Email", "IsAdmin", "Password", "Username" },
                values: new object[,]
                {
                    { 1L, "admin@example.com", true, "admin123", "admin" },
                    { 2L, "user@example.com", false, "tech123", "tech" }
                });

            migrationBuilder.InsertData(
                table: "ModesSet",
                columns: new[] { "Id", "IdFixture", "Name" },
                values: new object[,]
                {
                    { 1L, 1L, "RGB 12ch" },
                    { 2L, 2L, "Basic 8ch" }
                });

            migrationBuilder.InsertData(
                table: "ScenesSet",
                columns: new[] { "Id", "Date", "FadeIn", "FadeOut", "IdSpectacle", "Intensity", "Name", "Time" },
                values: new object[,]
                {
                    { 1L, new DateOnly(2024, 1, 10), 5, 5, 1L, 80, "Scene 1", 60 },
                    { 2L, new DateOnly(2024, 1, 12), 3, 4, 1L, 70, "Scene 2", 45 }
                });

            migrationBuilder.InsertData(
                table: "SequencesSet",
                columns: new[] { "Id", "DateCreation", "DateLastModification", "IdSpectacle", "Name" },
                values: new object[] { 1L, new DateOnly(2024, 1, 1), new DateOnly(2024, 1, 5), 1L, "Opening" });

            migrationBuilder.InsertData(
                table: "UserFixtureEntity",
                columns: new[] { "IdFixture", "IdUser" },
                values: new object[,]
                {
                    { 1L, 1L },
                    { 2L, 2L }
                });

            migrationBuilder.InsertData(
                table: "UserSpectacleEntity",
                columns: new[] { "IdSpectacle", "IdUser" },
                values: new object[,]
                {
                    { 1L, 1L },
                    { 1L, 2L }
                });

            migrationBuilder.InsertData(
                table: "ChannelsSet",
                columns: new[] { "Id", "IdMode", "IsTechnical", "NumChannel", "Type" },
                values: new object[,]
                {
                    { 1L, 1L, false, 1, 0 },
                    { 2L, 1L, false, 2, 1 },
                    { 3L, 1L, false, 3, 2 },
                    { 4L, 2L, true, 1, 0 }
                });

            migrationBuilder.InsertData(
                table: "SequenceSceneEntity",
                columns: new[] { "IdScene", "IdSequence", "Classify" },
                values: new object[,]
                {
                    { 1L, 1L, 1 },
                    { 2L, 1L, 2 }
                });

            migrationBuilder.InsertData(
                table: "SpectacleFixturesSet",
                columns: new[] { "Id", "Address", "IdMode", "IdSpectacle" },
                values: new object[,]
                {
                    { 1L, 1, 1L, 1L },
                    { 2L, 17, 2L, 1L }
                });

            migrationBuilder.InsertData(
                table: "ConfigurationEntity",
                columns: new[] { "IdChannel", "IdScene", "Value" },
                values: new object[,]
                {
                    { 1L, 1L, 255 },
                    { 2L, 1L, 200 },
                    { 3L, 1L, 180 },
                    { 4L, 2L, 220 }
                });

            migrationBuilder.InsertData(
                table: "SceneSpectacleFixtureEntity",
                columns: new[] { "IdScene", "IdSpectacleFixture" },
                values: new object[,]
                {
                    { 1L, 1L },
                    { 2L, 2L }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChannelsSet_IdMode",
                table: "ChannelsSet",
                column: "IdMode");

            migrationBuilder.CreateIndex(
                name: "IX_ConfigurationEntity_IdChannel",
                table: "ConfigurationEntity",
                column: "IdChannel");

            migrationBuilder.CreateIndex(
                name: "IX_ModesSet_IdFixture",
                table: "ModesSet",
                column: "IdFixture");

            migrationBuilder.CreateIndex(
                name: "IX_SceneSpectacleFixtureEntity_IdSpectacleFixture",
                table: "SceneSpectacleFixtureEntity",
                column: "IdSpectacleFixture");

            migrationBuilder.CreateIndex(
                name: "IX_ScenesSet_IdSpectacle",
                table: "ScenesSet",
                column: "IdSpectacle");

            migrationBuilder.CreateIndex(
                name: "IX_SequenceSceneEntity_IdScene",
                table: "SequenceSceneEntity",
                column: "IdScene");

            migrationBuilder.CreateIndex(
                name: "IX_SequencesSet_IdSpectacle",
                table: "SequencesSet",
                column: "IdSpectacle");

            migrationBuilder.CreateIndex(
                name: "IX_SpectacleFixturesSet_IdMode",
                table: "SpectacleFixturesSet",
                column: "IdMode");

            migrationBuilder.CreateIndex(
                name: "IX_SpectacleFixturesSet_IdSpectacle",
                table: "SpectacleFixturesSet",
                column: "IdSpectacle");

            migrationBuilder.CreateIndex(
                name: "IX_UserFixtureEntity_IdFixture",
                table: "UserFixtureEntity",
                column: "IdFixture");

            migrationBuilder.CreateIndex(
                name: "IX_UserSpectacleEntity_IdSpectacle",
                table: "UserSpectacleEntity",
                column: "IdSpectacle");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConfigurationEntity");

            migrationBuilder.DropTable(
                name: "SceneSpectacleFixtureEntity");

            migrationBuilder.DropTable(
                name: "SequenceSceneEntity");

            migrationBuilder.DropTable(
                name: "UserFixtureEntity");

            migrationBuilder.DropTable(
                name: "UserSpectacleEntity");

            migrationBuilder.DropTable(
                name: "ChannelsSet");

            migrationBuilder.DropTable(
                name: "SpectacleFixturesSet");

            migrationBuilder.DropTable(
                name: "ScenesSet");

            migrationBuilder.DropTable(
                name: "SequencesSet");

            migrationBuilder.DropTable(
                name: "UsersSet");

            migrationBuilder.DropTable(
                name: "ModesSet");

            migrationBuilder.DropTable(
                name: "SpectaclesSet");

            migrationBuilder.DropTable(
                name: "FixturesSet");
        }
    }
}
