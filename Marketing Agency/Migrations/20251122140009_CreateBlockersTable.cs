using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Marketing_Agency.Migrations
{
    /// <inheritdoc />
    public partial class CreateBlockersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Blockers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResponsibleTeamMemberId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResolvedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BlockerStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CampaignId = table.Column<int>(type: "int", nullable: false),
                    MarketingTaskId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blockers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Blockers_Campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "Campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Blockers_MarketingTasks_MarketingTaskId",
                        column: x => x.MarketingTaskId,
                        principalTable: "MarketingTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Blockers_TeamMembers_ResponsibleTeamMemberId",
                        column: x => x.ResponsibleTeamMemberId,
                        principalTable: "TeamMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Blockers_CampaignId",
                table: "Blockers",
                column: "CampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_Blockers_MarketingTaskId",
                table: "Blockers",
                column: "MarketingTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Blockers_ResponsibleTeamMemberId",
                table: "Blockers",
                column: "ResponsibleTeamMemberId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Blockers");
        }
    }
}
