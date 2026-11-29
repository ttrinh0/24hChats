using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chats24h.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSizeToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Size",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Size",
                table: "AspNetUsers");
        }
    }
}
