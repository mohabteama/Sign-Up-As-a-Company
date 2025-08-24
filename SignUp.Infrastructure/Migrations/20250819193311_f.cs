using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SignUp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class f : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AppUsers",
                table: "AppUsers");

            migrationBuilder.RenameTable(
                name: "AppUsers",
                newName: "Companies");

            migrationBuilder.RenameIndex(
                name: "IX_AppUsers_emailAddress",
                table: "Companies",
                newName: "IX_Companies_emailAddress");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Companies",
                table: "Companies",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Companies",
                table: "Companies");

            migrationBuilder.RenameTable(
                name: "Companies",
                newName: "AppUsers");

            migrationBuilder.RenameIndex(
                name: "IX_Companies_emailAddress",
                table: "AppUsers",
                newName: "IX_AppUsers_emailAddress");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppUsers",
                table: "AppUsers",
                column: "Id");
        }
    }
}
