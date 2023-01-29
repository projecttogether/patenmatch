using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BuddyBackendApi.Infrastructure.PostgresEFCore.Migrations
{
    public partial class AddHasLogoFieldToOrganization : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasLogo",
                table: "Organizations",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasLogo",
                table: "Organizations");
        }
    }
}
