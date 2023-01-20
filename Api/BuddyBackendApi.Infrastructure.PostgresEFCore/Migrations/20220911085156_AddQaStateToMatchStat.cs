using BuddyBackendApi.DomainModel;
using BuddyBackendApi.DomainModel.Mentees;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BuddyBackendApi.Infrastructure.PostgresEFCore.Migrations
{
    public partial class AddQaStateToMatchStat : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QaState",
                table: "MatchStats",
                type: "integer",
                nullable: false,
                defaultValue: (int)MatchStatQaState.Pending);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QaState",
                table: "MatchStats");
        }
    }
}
