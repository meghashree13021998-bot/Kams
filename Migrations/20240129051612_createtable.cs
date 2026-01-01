using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace panchayath.Migrations
{
    /// <inheritdoc />
    public partial class createtable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "APIintegrations",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    API = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    xmlbody = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReasonPhrase = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusCode = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APIintegrations", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CMDashboards",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    icon = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    scheme_id = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    scheme_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    scheme_name_kannada = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    main_title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    main_title_kannada = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    main_title_count = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    back_first_title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    back_first_title_kannada = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    back_first_title_count = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    back_second_title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    back_second_title_kannada = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    back_second_title_count = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    category_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    category_name_kannada = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    category_id = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    preference = table.Column<int>(type: "int", nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CMDashboards", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Names",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GP_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mobile_Number = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gram_panchayath_ID = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Names", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VisualizationCMs",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    scheme_id = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    scheme_title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    scheme_title_kannada = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    overview = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    overview_kannada = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    created_on = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisualizationCMs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Content",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    scheme_id = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    iframe_URL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    order = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VisualizationCMid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Content", x => x.id);
                    table.ForeignKey(
                        name: "FK_Content_VisualizationCMs_VisualizationCMid",
                        column: x => x.VisualizationCMid,
                        principalTable: "VisualizationCMs",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Content_VisualizationCMid",
                table: "Content",
                column: "VisualizationCMid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APIintegrations");

            migrationBuilder.DropTable(
                name: "CMDashboards");

            migrationBuilder.DropTable(
                name: "Content");

            migrationBuilder.DropTable(
                name: "Names");

            migrationBuilder.DropTable(
                name: "VisualizationCMs");
        }
    }
}
