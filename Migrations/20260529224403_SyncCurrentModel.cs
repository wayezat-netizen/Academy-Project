using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZamZamAcademy.Migrations
{
    /// <inheritdoc />
    public partial class SyncCurrentModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "TrialRequests",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<string>(
                name: "AdminNotes",
                table: "TrialRequests",
                type: "TEXT",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CourseOfInterest",
                table: "TrialRequests",
                type: "TEXT",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StatusUpdatedAt",
                table: "TrialRequests",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatsAppNumber",
                table: "TrialRequests",
                type: "TEXT",
                maxLength: 25,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdminNotes",
                table: "Enrollments",
                type: "TEXT",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CameFromTrial",
                table: "Enrollments",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CourseType",
                table: "Enrollments",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SelectedCourse",
                table: "Enrollments",
                type: "TEXT",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Enrollments",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StudentAge",
                table: "Enrollments",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TutorPreference",
                table: "Enrollments",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "No Preference");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdminNotes",
                table: "TrialRequests");

            migrationBuilder.DropColumn(
                name: "CourseOfInterest",
                table: "TrialRequests");

            migrationBuilder.DropColumn(
                name: "StatusUpdatedAt",
                table: "TrialRequests");

            migrationBuilder.DropColumn(
                name: "WhatsAppNumber",
                table: "TrialRequests");

            migrationBuilder.DropColumn(
                name: "AdminNotes",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "CameFromTrial",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "CourseType",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "SelectedCourse",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "StudentAge",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "TutorPreference",
                table: "Enrollments");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "TrialRequests",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 50);
        }
    }
}
