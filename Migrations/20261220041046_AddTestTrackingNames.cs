using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ValidationTrack.Migrations
{
    /// <inheritdoc />
    public partial class AddTestTrackingNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReviewedBy",
                table: "TestCases",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TestedBy",
                table: "TestCases",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReviewedBy",
                table: "TestCases");

            migrationBuilder.DropColumn(
                name: "TestedBy",
                table: "TestCases");
        }
    }
}
