using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BuddyBackendApi.Infrastructure.PostgresEFCore.Migrations
{
    public partial class AddAndRenameLocalsFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Enabled",
                table: "Organizations",
                newName: "EnabledNewcomer");

            migrationBuilder.AddColumn<bool>(
                name: "EnabledLocals",
                table: "Organizations",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "InfoText",
                table: "Organizations",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WebsiteUrl",
                table: "Organizations",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EnabledLocals",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "InfoText",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "WebsiteUrl",
                table: "Organizations");

            migrationBuilder.RenameColumn(
                name: "EnabledNewcomer",
                table: "Organizations",
                newName: "Enabled");
        }
    }
}
