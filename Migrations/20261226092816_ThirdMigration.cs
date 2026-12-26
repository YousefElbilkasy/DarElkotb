using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DarElkotb.Migrations
{
    /// <inheritdoc />
    public partial class ThirdMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Only the empty portraits are replaced, so one that was set by hand is kept
            migrationBuilder.Sql("UPDATE [Authors] SET [ProfileImage] = N'default.jpg' WHERE [Id] IN (2, 3) AND [ProfileImage] = N'';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                column: "ProfileImage",
                value: "");

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                column: "ProfileImage",
                value: "");
        }
    }
}
