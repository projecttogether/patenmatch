using System;
using System.Collections.Generic;
using BuddyBackendApi.DomainModel;
using Microsoft.EntityFrameworkCore.Migrations;
using NpgsqlTypes;

#nullable disable

namespace BuddyBackendApi.Infrastructure.PostgresEFCore.Migrations
{
    public partial class AddContactOrganizationStat : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LocalsContactOrganizationStats",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Location = table.Column<NpgsqlPoint>(type: "point", nullable: false),
                    TargetGroups = table.Column<IEnumerable<TargetGroup>>(type: "json", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocalsContactOrganizationStats", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LocalsContactOrganizationStats");
        }
    }
}
