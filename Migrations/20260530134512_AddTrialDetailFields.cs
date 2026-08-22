using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZamZamAcademy.Migrations
{
    /// <inheritdoc />
    public partial class AddTrialDetailFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "TrialRequests",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CountryCode",
                table: "TrialRequests",
                type: "TEXT",
                maxLength: 5,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CourseType",
                table: "TrialRequests",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ParentName",
                table: "TrialRequests",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PreferredTime",
                table: "TrialRequests",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StudentAge",
                table: "TrialRequests",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TutorPreference",
                table: "TrialRequests",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "No Preference");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Country",
                table: "TrialRequests");

            migrationBuilder.DropColumn(
                name: "CountryCode",
                table: "TrialRequests");

            migrationBuilder.DropColumn(
                name: "CourseType",
                table: "TrialRequests");

            migrationBuilder.DropColumn(
                name: "ParentName",
                table: "TrialRequests");

            migrationBuilder.DropColumn(
                name: "PreferredTime",
                table: "TrialRequests");

            migrationBuilder.DropColumn(
                name: "StudentAge",
                table: "TrialRequests");

            migrationBuilder.DropColumn(
                name: "TutorPreference",
                table: "TrialRequests");
        }
    }
}
