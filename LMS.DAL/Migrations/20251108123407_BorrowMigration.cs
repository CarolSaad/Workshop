using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LMS.DAL.Migrations
{
    /// <inheritdoc />
    public partial class BorrowMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Borrow",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Borrow", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Borrow_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Borrow_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Borrow",
                columns: new[] { "Id", "BookId", "CreatedOn", "IsActive", "ReturnDate", "UserId" },
                values: new object[,]
                {
                    { 1, 3, new DateTime(2025, 11, 8, 14, 34, 6, 893, DateTimeKind.Local).AddTicks(9162), true, new DateTime(2025, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "3283b263-27cb-4089-8725-31349519c70e" },
                    { 2, 2, new DateTime(2025, 11, 8, 14, 34, 6, 893, DateTimeKind.Local).AddTicks(9190), true, new DateTime(2025, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "3283b263-27cb-4089-8725-31349519c70e" },
                    { 3, 4, new DateTime(2025, 11, 8, 14, 34, 6, 893, DateTimeKind.Local).AddTicks(9192), true, new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "cf568357-6f80-40bc-9054-e8fbb0c53453" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Borrow_BookId",
                table: "Borrow",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Borrow_UserId",
                table: "Borrow",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Borrow");
        }
    }
}
