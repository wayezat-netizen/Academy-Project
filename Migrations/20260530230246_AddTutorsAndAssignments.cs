using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZamZamAcademy.Migrations
{
    /// <inheritdoc />
    public partial class AddTutorsAndAssignments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AssignedTutorId",
                table: "TrialRequests",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AssignedTutorId",
                table: "Enrollments",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Tutors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    WhatsAppNumber = table.Column<string>(type: "TEXT", maxLength: 25, nullable: false),
                    Specialty = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Quran"),
                    Gender = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, defaultValue: "No Preference"),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "Available"),
                    Timezone = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tutors", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tutors");

            migrationBuilder.DropColumn(
                name: "AssignedTutorId",
                table: "TrialRequests");

            migrationBuilder.DropColumn(
                name: "AssignedTutorId",
                table: "Enrollments");
        }
    }
}
