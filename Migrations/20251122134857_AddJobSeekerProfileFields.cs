using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CaughtOnJob.Migrations
{
    /// <inheritdoc />
    public partial class AddJobSeekerProfileFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AvailabilityDate",
                table: "JobSeekers",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Certifications",
                table: "JobSeekers",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfBirth",
                table: "JobSeekers",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ExpectedSalary",
                table: "JobSeekers",
                type: "decimal(65,30)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobPreferences",
                table: "JobSeekers",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Languages",
                table: "JobSeekers",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "LinkedInUrl",
                table: "JobSeekers",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "PortfolioUrl",
                table: "JobSeekers",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "ProfilePicture",
                table: "JobSeekers",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Summary",
                table: "JobSeekers",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvailabilityDate",
                table: "JobSeekers");

            migrationBuilder.DropColumn(
                name: "Certifications",
                table: "JobSeekers");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "JobSeekers");

            migrationBuilder.DropColumn(
                name: "ExpectedSalary",
                table: "JobSeekers");

            migrationBuilder.DropColumn(
                name: "JobPreferences",
                table: "JobSeekers");

            migrationBuilder.DropColumn(
                name: "Languages",
                table: "JobSeekers");

            migrationBuilder.DropColumn(
                name: "LinkedInUrl",
                table: "JobSeekers");

            migrationBuilder.DropColumn(
                name: "PortfolioUrl",
                table: "JobSeekers");

            migrationBuilder.DropColumn(
                name: "ProfilePicture",
                table: "JobSeekers");

            migrationBuilder.DropColumn(
                name: "Summary",
                table: "JobSeekers");
        }
    }
}
