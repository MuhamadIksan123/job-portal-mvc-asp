using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortalNew.DataAccesss.Migrations
{
    /// <inheritdoc />
    public partial class updatedATApplicationUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdateAt",
                table: "AspNetUsers",
                newName: "UpdatedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "AspNetUsers",
                newName: "UpdateAt");
        }
    }
}
