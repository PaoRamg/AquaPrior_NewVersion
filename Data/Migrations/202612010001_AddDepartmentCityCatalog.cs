using AquaPrior.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AquaPrior.Data.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("202612010001_AddDepartmentCityCatalog")]
public sealed class AddDepartmentCityCatalog : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Departments",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
            },
            constraints: table => table.PrimaryKey("PK_Departments", x => x.Id));

        migrationBuilder.CreateTable(
            name: "Cities",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                DepartmentId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cities", x => x.Id);
                table.ForeignKey(
                    name: "FK_Cities_Departments_DepartmentId",
                    column: x => x.DepartmentId,
                    principalTable: "Departments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.AddColumn<int>(
            name: "CityId",
            table: "Reports",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "CityId",
            table: "Incidents",
            type: "int",
            nullable: true);

        migrationBuilder.CreateIndex("IX_Departments_Name", "Departments", "Name", unique: true);
        migrationBuilder.CreateIndex("IX_Cities_DepartmentId_Name", "Cities", new[] { "DepartmentId", "Name" }, unique: true);
        migrationBuilder.CreateIndex("IX_Reports_CityId", "Reports", "CityId");
        migrationBuilder.CreateIndex("IX_Incidents_CityId", "Incidents", "CityId");

        migrationBuilder.AddForeignKey(
            name: "FK_Reports_Cities_CityId",
            table: "Reports",
            column: "CityId",
            principalTable: "Cities",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);

        migrationBuilder.AddForeignKey(
            name: "FK_Incidents_Cities_CityId",
            table: "Incidents",
            column: "CityId",
            principalTable: "Cities",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey("FK_Reports_Cities_CityId", "Reports");
        migrationBuilder.DropForeignKey("FK_Incidents_Cities_CityId", "Incidents");
        migrationBuilder.DropIndex("IX_Reports_CityId", "Reports");
        migrationBuilder.DropIndex("IX_Incidents_CityId", "Incidents");
        migrationBuilder.DropColumn("CityId", "Reports");
        migrationBuilder.DropColumn("CityId", "Incidents");
        migrationBuilder.DropTable("Cities");
        migrationBuilder.DropTable("Departments");
    }
}
