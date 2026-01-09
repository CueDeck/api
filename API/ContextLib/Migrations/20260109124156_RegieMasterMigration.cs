using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ContextLib.Migrations
{
    /// <inheritdoc />
    public partial class RegieMasterMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsAdmin = table.Column<bool>(type: "bit", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FixturesSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manufacturer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FixturesSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SequencesSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateCreation = table.Column<DateOnly>(type: "date", nullable: false),
                    DateLastModification = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SequencesSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SpectaclesSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpectaclesSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<long>(type: "bigint", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    RoleId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ModesSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdFixture = table.Column<long>(type: "bigint", nullable: false)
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
                name: "UserFixtureEntity",
                columns: table => new
                {
                    IdUser = table.Column<long>(type: "bigint", nullable: false),
                    IdFixture = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserFixtureEntity", x => new { x.IdUser, x.IdFixture });
                    table.ForeignKey(
                        name: "FK_UserFixtureEntity_AspNetUsers_IdUser",
                        column: x => x.IdUser,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserFixtureEntity_FixturesSet_IdFixture",
                        column: x => x.IdFixture,
                        principalTable: "FixturesSet",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ScenesSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Time = table.Column<int>(type: "int", nullable: false),
                    FadeIn = table.Column<int>(type: "int", nullable: false),
                    FadeOut = table.Column<int>(type: "int", nullable: false),
                    Intensity = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdSpectacle = table.Column<long>(type: "bigint", nullable: false)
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
                name: "SequenceSpectacleEntity",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Place = table.Column<int>(type: "int", nullable: false),
                    IdSequence = table.Column<long>(type: "bigint", nullable: false),
                    IdSpectacle = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SequenceSpectacleEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SequenceSpectacleEntity_SequencesSet_IdSequence",
                        column: x => x.IdSequence,
                        principalTable: "SequencesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SequenceSpectacleEntity_SpectaclesSet_IdSpectacle",
                        column: x => x.IdSpectacle,
                        principalTable: "SpectaclesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserSpectacleEntity",
                columns: table => new
                {
                    IdUser = table.Column<long>(type: "bigint", nullable: false),
                    IdSpectacle = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSpectacleEntity", x => new { x.IdUser, x.IdSpectacle });
                    table.ForeignKey(
                        name: "FK_UserSpectacleEntity_AspNetUsers_IdUser",
                        column: x => x.IdUser,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserSpectacleEntity_SpectaclesSet_IdSpectacle",
                        column: x => x.IdSpectacle,
                        principalTable: "SpectaclesSet",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ChannelsSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<int>(type: "int", nullable: false),
                    IsTechnical = table.Column<bool>(type: "bit", nullable: false),
                    NumChannel = table.Column<int>(type: "int", nullable: false),
                    IdMode = table.Column<long>(type: "bigint", nullable: false)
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
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<int>(type: "int", nullable: false),
                    IdSpectacle = table.Column<long>(type: "bigint", nullable: false),
                    IdMode = table.Column<long>(type: "bigint", nullable: false)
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
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Classify = table.Column<int>(type: "int", nullable: false),
                    IdSequence = table.Column<long>(type: "bigint", nullable: false),
                    IdScene = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SequenceSceneEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SequenceSceneEntity_ScenesSet_IdScene",
                        column: x => x.IdScene,
                        principalTable: "ScenesSet",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SequenceSceneEntity_SequencesSet_IdSequence",
                        column: x => x.IdSequence,
                        principalTable: "SequencesSet",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ConfigurationEntity",
                columns: table => new
                {
                    IdScene = table.Column<long>(type: "bigint", nullable: false),
                    IdChannel = table.Column<long>(type: "bigint", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfigurationEntity", x => new { x.IdScene, x.IdChannel });
                    table.ForeignKey(
                        name: "FK_ConfigurationEntity_ChannelsSet_IdChannel",
                        column: x => x.IdChannel,
                        principalTable: "ChannelsSet",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConfigurationEntity_ScenesSet_IdScene",
                        column: x => x.IdScene,
                        principalTable: "ScenesSet",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SceneSpectacleFixtureEntity",
                columns: table => new
                {
                    IdSpectacleFixture = table.Column<long>(type: "bigint", nullable: false),
                    IdScene = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SceneSpectacleFixtureEntity", x => new { x.IdScene, x.IdSpectacleFixture });
                    table.ForeignKey(
                        name: "FK_SceneSpectacleFixtureEntity_ScenesSet_IdScene",
                        column: x => x.IdScene,
                        principalTable: "ScenesSet",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SceneSpectacleFixtureEntity_SpectacleFixturesSet_IdSpectacleFixture",
                        column: x => x.IdSpectacleFixture,
                        principalTable: "SpectacleFixturesSet",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SpectacleFixtureConfigurationEntity",
                columns: table => new
                {
                    IdSpectacleFixture = table.Column<long>(type: "bigint", nullable: false),
                    IdChannel = table.Column<long>(type: "bigint", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpectacleFixtureConfigurationEntity", x => new { x.IdSpectacleFixture, x.IdChannel });
                    table.ForeignKey(
                        name: "FK_SpectacleFixtureConfigurationEntity_ChannelsSet_IdChannel",
                        column: x => x.IdChannel,
                        principalTable: "ChannelsSet",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SpectacleFixtureConfigurationEntity_SpectacleFixturesSet_IdSpectacleFixture",
                        column: x => x.IdSpectacleFixture,
                        principalTable: "SpectacleFixturesSet",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { 1L, null, "ADMIN", "ADMIN" },
                    { 2L, null, "USER", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "IsAdmin", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { 1L, 0, "c145a256-20ef-4d5c-a536-37e4a4a666be", "world.overlord@gmail.com", true, false, false, null, "WORLD.OVERLORD@GMAIL.COM", "WORLD.OVERLORD@GMAIL.COM", "AQAAAAIAAYagAAAAEOpcO5CMdDrUbpmtGp+Lx0EnxDlxDArI4e2UM83rkHjFF3yp+beTcqi4MgaYbyNvdg==", null, false, "8bcbe3a0-f5fc-407a-8d3d-6917c4112116", false, "WorldOverLord" },
                    { 2L, 0, "e47c94de-3fe8-4eeb-a877-153b24b31a26", "user.test@gmail.com", true, false, false, null, "USER.TEST@GMAIL.COM", "USER.TEST@GMAIL.COM", "AQAAAAIAAYagAAAAEBZWsqGvLGPOR97bO+2dKws7z83b6zCCXQ1+A7ne0muPuXMeWZOAtKOXXep19W2DYg==", null, false, "fdcb7969-11e5-4644-a432-a4ddb25eab65", false, "UserTest" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { 1L, 1L },
                    { 2L, 2L }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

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
                name: "IX_SequenceSceneEntity_IdSequence",
                table: "SequenceSceneEntity",
                column: "IdSequence");

            migrationBuilder.CreateIndex(
                name: "IX_SequenceSpectacleEntity_IdSequence",
                table: "SequenceSpectacleEntity",
                column: "IdSequence");

            migrationBuilder.CreateIndex(
                name: "IX_SequenceSpectacleEntity_IdSpectacle",
                table: "SequenceSpectacleEntity",
                column: "IdSpectacle");

            migrationBuilder.CreateIndex(
                name: "IX_SpectacleFixtureConfigurationEntity_IdChannel",
                table: "SpectacleFixtureConfigurationEntity",
                column: "IdChannel");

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
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "ConfigurationEntity");

            migrationBuilder.DropTable(
                name: "SceneSpectacleFixtureEntity");

            migrationBuilder.DropTable(
                name: "SequenceSceneEntity");

            migrationBuilder.DropTable(
                name: "SequenceSpectacleEntity");

            migrationBuilder.DropTable(
                name: "SpectacleFixtureConfigurationEntity");

            migrationBuilder.DropTable(
                name: "UserFixtureEntity");

            migrationBuilder.DropTable(
                name: "UserSpectacleEntity");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "ScenesSet");

            migrationBuilder.DropTable(
                name: "SequencesSet");

            migrationBuilder.DropTable(
                name: "ChannelsSet");

            migrationBuilder.DropTable(
                name: "SpectacleFixturesSet");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "ModesSet");

            migrationBuilder.DropTable(
                name: "SpectaclesSet");

            migrationBuilder.DropTable(
                name: "FixturesSet");
        }
    }
}
