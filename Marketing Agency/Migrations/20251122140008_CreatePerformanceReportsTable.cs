using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Marketing_Agency.Migrations
{
    /// <inheritdoc />
    public partial class CreatePerformanceReportsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PerformanceReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReportPeriodStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReportPeriodEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KeyMetrics = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AchievedResults = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Recommendations = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GeneratedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CampaignId = table.Column<int>(type: "int", nullable: false),
                    CreativeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerformanceReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PerformanceReports_Campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "Campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PerformanceReports_Creatives_CreativeId",
                        column: x => x.CreativeId,
                        principalTable: "Creatives",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PerformanceReports_CampaignId",
                table: "PerformanceReports",
                column: "CampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_PerformanceReports_CreativeId",
                table: "PerformanceReports",
                column: "CreativeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PerformanceReports");
        }
    }
}
