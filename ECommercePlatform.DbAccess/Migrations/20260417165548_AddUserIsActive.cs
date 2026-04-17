using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommercePlatform.DbAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddUserIsActive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Users_UserRole_Valid",
                table: "Users");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Users_UserRole_Valid",
                table: "Users",
                sql: "\"UserRole\" IN (0, 1, 2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Users_UserRole_Valid",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Users");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Users_UserRole_Valid",
                table: "Users",
                sql: "\"UserRole\" IN (0, 1, 2, 3)");
        }
    }
}
