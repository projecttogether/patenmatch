using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BuddyBackendApi.Infrastructure.PostgresEFCore.Migrations
{
    public partial class AddEnabledToOrganization : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Enabled",
                table: "Organizations",
                type: "boolean",
                nullable: false,
                defaultValue: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Enabled",
                table: "Organizations");
        }
    }
}
