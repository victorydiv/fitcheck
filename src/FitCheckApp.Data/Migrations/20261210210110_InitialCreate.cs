using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitCheckApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Applications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false, collation: "NOCASE"),
                    Category = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Vendor = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Url = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CapabilityFeatures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Category = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false, collation: "NOCASE"),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CapabilityFeatures", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SiteProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Category = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false, collation: "NOCASE"),
                    IsDefault = table.Column<bool>(type: "INTEGER", nullable: false),
                    Users = table.Column<int>(type: "INTEGER", nullable: true),
                    Licenses = table.Column<int>(type: "INTEGER", nullable: true),
                    DockDoors = table.Column<int>(type: "INTEGER", nullable: true),
                    Assets = table.Column<int>(type: "INTEGER", nullable: true),
                    Gates = table.Column<int>(type: "INTEGER", nullable: true),
                    LanesPerGate = table.Column<int>(type: "INTEGER", nullable: true),
                    JockeyUnits = table.Column<int>(type: "INTEGER", nullable: true),
                    Buildings = table.Column<int>(type: "INTEGER", nullable: true),
                    TransactionsPerMonth = table.Column<int>(type: "INTEGER", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteProfiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ComparisonMembers",
                columns: table => new
                {
                    Category = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    ApplicationId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComparisonMembers", x => new { x.Category, x.ApplicationId });
                    table.ForeignKey(
                        name: "FK_ComparisonMembers_Applications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ComparisonSettings",
                columns: table => new
                {
                    Category = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    StandardApplicationId = table.Column<int>(type: "INTEGER", nullable: true),
                    SwitchMargin = table.Column<int>(type: "INTEGER", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComparisonSettings", x => x.Category);
                    table.ForeignKey(
                        name: "FK_ComparisonSettings_Applications_StandardApplicationId",
                        column: x => x.StandardApplicationId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PricingLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Category = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    ApplicationId = table.Column<int>(type: "INTEGER", nullable: false),
                    Label = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Basis = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Unit = table.Column<string>(type: "TEXT", maxLength: 40, nullable: true),
                    Quantity = table.Column<decimal>(type: "TEXT", nullable: true),
                    UnitPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                    Frequency = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Minimum = table.Column<decimal>(type: "TEXT", nullable: true),
                    Source = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    AsOf = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    Note = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PricingLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PricingLines_Applications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeatureAssessments",
                columns: table => new
                {
                    FeatureId = table.Column<int>(type: "INTEGER", nullable: false),
                    ApplicationId = table.Column<int>(type: "INTEGER", nullable: false),
                    Availability = table.Column<string>(type: "TEXT", maxLength: 10, nullable: true),
                    Strength = table.Column<string>(type: "TEXT", maxLength: 10, nullable: true),
                    Note = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeatureAssessments", x => new { x.FeatureId, x.ApplicationId });
                    table.ForeignKey(
                        name: "FK_FeatureAssessments_Applications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeatureAssessments_CapabilityFeatures_FeatureId",
                        column: x => x.FeatureId,
                        principalTable: "CapabilityFeatures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FitChecks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Category = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Customer = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    SiteProfileId = table.Column<int>(type: "INTEGER", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                    AllowMultiple = table.Column<bool>(type: "INTEGER", nullable: false),
                    RecommendedApplicationId = table.Column<int>(type: "INTEGER", nullable: true),
                    Verdict = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    ChosenApplicationId = table.Column<int>(type: "INTEGER", nullable: true),
                    OverrideReason = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FitChecks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FitChecks_Applications_ChosenApplicationId",
                        column: x => x.ChosenApplicationId,
                        principalTable: "Applications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_FitChecks_SiteProfiles_SiteProfileId",
                        column: x => x.SiteProfileId,
                        principalTable: "SiteProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "FitRequirements",
                columns: table => new
                {
                    FitCheckId = table.Column<int>(type: "INTEGER", nullable: false),
                    FeatureId = table.Column<int>(type: "INTEGER", nullable: false),
                    Importance = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FitRequirements", x => new { x.FitCheckId, x.FeatureId });
                    table.ForeignKey(
                        name: "FK_FitRequirements_CapabilityFeatures_FeatureId",
                        column: x => x.FeatureId,
                        principalTable: "CapabilityFeatures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FitRequirements_FitChecks_FitCheckId",
                        column: x => x.FitCheckId,
                        principalTable: "FitChecks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Applications_Category",
                table: "Applications",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_Name",
                table: "Applications",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CapabilityFeatures_Category_Name",
                table: "CapabilityFeatures",
                columns: new[] { "Category", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ComparisonMembers_ApplicationId",
                table: "ComparisonMembers",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_ComparisonSettings_StandardApplicationId",
                table: "ComparisonSettings",
                column: "StandardApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_FeatureAssessments_ApplicationId",
                table: "FeatureAssessments",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_FitChecks_Category",
                table: "FitChecks",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_FitChecks_ChosenApplicationId",
                table: "FitChecks",
                column: "ChosenApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_FitChecks_SiteProfileId",
                table: "FitChecks",
                column: "SiteProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_FitRequirements_FeatureId",
                table: "FitRequirements",
                column: "FeatureId");

            migrationBuilder.CreateIndex(
                name: "IX_PricingLines_ApplicationId",
                table: "PricingLines",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_PricingLines_Category_ApplicationId",
                table: "PricingLines",
                columns: new[] { "Category", "ApplicationId" });

            migrationBuilder.CreateIndex(
                name: "IX_SiteProfiles_Category_Name",
                table: "SiteProfiles",
                columns: new[] { "Category", "Name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ComparisonMembers");

            migrationBuilder.DropTable(
                name: "ComparisonSettings");

            migrationBuilder.DropTable(
                name: "FeatureAssessments");

            migrationBuilder.DropTable(
                name: "FitRequirements");

            migrationBuilder.DropTable(
                name: "PricingLines");

            migrationBuilder.DropTable(
                name: "CapabilityFeatures");

            migrationBuilder.DropTable(
                name: "FitChecks");

            migrationBuilder.DropTable(
                name: "Applications");

            migrationBuilder.DropTable(
                name: "SiteProfiles");
        }
    }
}
