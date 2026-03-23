using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ContextLib.Migrations
{
    /// <inheritdoc />
    public partial class migraOrigin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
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
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IsAdmin = table.Column<bool>(type: "boolean", nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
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
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Manufacturer = table.Column<string>(type: "text", nullable: false),
                    Reference = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FixturesSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Token = table.Column<string>(type: "text", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Revoked = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SequencesSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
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
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpectaclesSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<long>(type: "bigint", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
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
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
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
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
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
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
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
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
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
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Time = table.Column<int>(type: "integer", nullable: false),
                    FadeIn = table.Column<int>(type: "integer", nullable: false),
                    FadeOut = table.Column<int>(type: "integer", nullable: false),
                    Intensity = table.Column<int>(type: "integer", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                name: "SequenceSpectaclesSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Place = table.Column<int>(type: "integer", nullable: false),
                    IdSequence = table.Column<long>(type: "bigint", nullable: false),
                    IdSpectacle = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SequenceSpectaclesSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SequenceSpectaclesSet_SequencesSet_IdSequence",
                        column: x => x.IdSequence,
                        principalTable: "SequencesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SequenceSpectaclesSet_SpectaclesSet_IdSpectacle",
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
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserSpectacleEntity_SpectaclesSet_IdSpectacle",
                        column: x => x.IdSpectacle,
                        principalTable: "SpectaclesSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChannelsSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    IsTechnical = table.Column<bool>(type: "boolean", nullable: false),
                    NumChannel = table.Column<int>(type: "integer", nullable: false),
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
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Address = table.Column<int>(type: "integer", nullable: false),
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
                name: "SequenceScenesSet",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Classify = table.Column<int>(type: "integer", nullable: false),
                    IdSequence = table.Column<long>(type: "bigint", nullable: false),
                    IdScene = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SequenceScenesSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SequenceScenesSet_ScenesSet_IdScene",
                        column: x => x.IdScene,
                        principalTable: "ScenesSet",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SequenceScenesSet_SequencesSet_IdSequence",
                        column: x => x.IdSequence,
                        principalTable: "SequencesSet",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ConfigurationsSet",
                columns: table => new
                {
                    IdScene = table.Column<long>(type: "bigint", nullable: false),
                    IdChannel = table.Column<long>(type: "bigint", nullable: false),
                    Value = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConfigurationsSet", x => new { x.IdScene, x.IdChannel });
                    table.ForeignKey(
                        name: "FK_ConfigurationsSet_ChannelsSet_IdChannel",
                        column: x => x.IdChannel,
                        principalTable: "ChannelsSet",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConfigurationsSet_ScenesSet_IdScene",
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
                        name: "FK_SceneSpectacleFixtureEntity_SpectacleFixturesSet_IdSpectacl~",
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
                    Value = table.Column<int>(type: "integer", nullable: false)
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
                        name: "FK_SpectacleFixtureConfigurationEntity_SpectacleFixturesSet_Id~",
                        column: x => x.IdSpectacleFixture,
                        principalTable: "SpectacleFixturesSet",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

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
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChannelsSet_IdMode",
                table: "ChannelsSet",
                column: "IdMode");

            migrationBuilder.CreateIndex(
                name: "IX_ConfigurationsSet_IdChannel",
                table: "ConfigurationsSet",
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
                name: "IX_SequenceScenesSet_IdScene",
                table: "SequenceScenesSet",
                column: "IdScene");

            migrationBuilder.CreateIndex(
                name: "IX_SequenceScenesSet_IdSequence",
                table: "SequenceScenesSet",
                column: "IdSequence");

            migrationBuilder.CreateIndex(
                name: "IX_SequenceSpectaclesSet_IdSequence",
                table: "SequenceSpectaclesSet",
                column: "IdSequence");

            migrationBuilder.CreateIndex(
                name: "IX_SequenceSpectaclesSet_IdSpectacle",
                table: "SequenceSpectaclesSet",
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
                name: "ConfigurationsSet");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "SceneSpectacleFixtureEntity");

            migrationBuilder.DropTable(
                name: "SequenceScenesSet");

            migrationBuilder.DropTable(
                name: "SequenceSpectaclesSet");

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
