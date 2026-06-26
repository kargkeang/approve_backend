using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IT_03_1_v1.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Documents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DocumentCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Documents",
                columns: new[] { "Id", "DocumentCode", "DocumentName", "Reason", "Status", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "xxxxx", "รายการที่ 1", null, 0, null, null },
                    { 2, "xxxxx", "รายการที่ 2", null, 0, null, null },
                    { 3, "xxxxx", "รายการที่ 3", null, 0, null, null },
                    { 4, "xxxxx", "รายการที่ 4", null, 0, null, null },
                    { 5, "xxxxx", "รายการที่ 5", null, 0, null, null },
                    { 6, "xxxxx", "รายการที่ 6", null, 0, null, null },
                    { 7, "xxxxx", "รายการที่ 7", null, 0, null, null },
                    { 8, "xxxxx", "รายการที่ 8", null, 0, null, null },
                    { 9, "xxxxx", "รายการที่ 9", null, 0, null, null },
                    { 10, "xxxxx", "รายการที่ 10", null, 0, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Documents");
        }
    }
}
