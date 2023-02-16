using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BuddyBackendApi.Infrastructure.PostgresEFCore.Migrations
{
    public partial class ReplaceHasLogoWithLogoId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasLogo",
                table: "Organizations");

            migrationBuilder.AddColumn<Guid>(
                name: "LogoId",
                table: "Organizations",
                type: "uuid",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LogoId",
                table: "Organizations");

            migrationBuilder.AddColumn<bool>(
                name: "HasLogo",
                table: "Organizations",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
