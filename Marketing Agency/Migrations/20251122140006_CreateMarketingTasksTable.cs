using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Marketing_Agency.Migrations
{
    /// <inheritdoc />
    public partial class CreateMarketingTasksTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MarketingTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CampaignId = table.Column<int>(type: "int", nullable: false),
                    AssignedToTeamMemberId = table.Column<int>(type: "int", nullable: false),
                    Deadline = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MarketingTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MarketingTasks_Campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "Campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MarketingTasks_TeamMembers_AssignedToTeamMemberId",
                        column: x => x.AssignedToTeamMemberId,
                        principalTable: "TeamMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MarketingTasks_CampaignId",
                table: "MarketingTasks",
                column: "CampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_MarketingTasks_AssignedToTeamMemberId",
                table: "MarketingTasks",
                column: "AssignedToTeamMemberId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MarketingTasks");
        }
    }
}
