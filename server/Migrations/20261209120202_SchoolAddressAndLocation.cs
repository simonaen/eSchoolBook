using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

namespace SchoolBook.Migrations
{
    public partial class SchoolAddressAndLocation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS postgis;");

            migrationBuilder.Sql(
                @"UPDATE ""Schools""
                SET ""Address"" = CASE
                    WHEN ""Number"" <> 0 AND NULLIF(BTRIM(""Address""), '') IS NOT NULL
                        THEN 'No. ' || ""Number""::text || ' - ' || BTRIM(""Address"")
                    WHEN ""Number"" <> 0
                        THEN 'No. ' || ""Number""::text
                    ELSE NULLIF(BTRIM(""Address""), '')
                END;");

            migrationBuilder.DropColumn(
                name: "Number",
                table: "Schools");

            migrationBuilder.AddColumn<Point>(
                name: "Location",
                table: "Schools",
                type: "geometry(Point,4326)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Location",
                table: "Schools");

            migrationBuilder.AddColumn<int>(
                name: "Number",
                table: "Schools",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(
                @"UPDATE ""Schools""
                SET ""Number"" = CASE
                        WHEN ""Address"" ~ '^No\. [0-9]+'
                            THEN substring(""Address"" from '^No\. ([0-9]+)')::integer
                        ELSE 0
                    END,
                    ""Address"" = CASE
                        WHEN ""Address"" ~ '^No\. [0-9]+ - '
                            THEN substring(""Address"" from '^No\. [0-9]+ - (.*)$')
                        ELSE ""Address""
                    END;");
        }
    }
}
