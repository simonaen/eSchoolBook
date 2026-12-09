using Microsoft.EntityFrameworkCore.Migrations;

namespace SchoolBook.Migrations
{
    public partial class SchoolWebsiteTypeAndArcGisId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ArcGisObjectId",
                table: "Schools",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "Schools",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Website",
                table: "Schools",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Schools_ArcGisObjectId",
                table: "Schools",
                column: "ArcGisObjectId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Schools_ArcGisObjectId",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "ArcGisObjectId",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "Website",
                table: "Schools");
        }
    }
}
