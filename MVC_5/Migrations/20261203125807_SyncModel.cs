using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVC_Demo_S04.Migrations
{
    /// <inheritdoc />
    public partial class SyncModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "GymUser_EmailCheck1",
                table: "Trainers");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_EmailCheck1",
                table: "Trainers",
                sql: "Email LIKE '_%@_%._%'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "GymUser_EmailCheck1",
                table: "Trainers");

            migrationBuilder.AddCheckConstraint(
                name: "GymUser_EmailCheck1",
                table: "Trainers",
                sql: "Email LIKE '_%@_% ._ %'");
        }
    }
}
