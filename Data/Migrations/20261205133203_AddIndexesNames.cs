using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finly.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexesNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_users_NormalizedEmail",
                table: "users",
                newName: "IX_Users_Email");

            migrationBuilder.RenameIndex(
                name: "IX_categories_user_id_NormalizedName",
                table: "categories",
                newName: "IX_Category_UserId_Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_Users_Email",
                table: "users",
                newName: "IX_users_NormalizedEmail");

            migrationBuilder.RenameIndex(
                name: "IX_Category_UserId_Name",
                table: "categories",
                newName: "IX_categories_user_id_NormalizedName");
        }
    }
}
