using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nexus_Service_Marketing.Migrations
{
    /// <inheritdoc />
    public partial class AddAccountIdToConnection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccountId",
                table: "Connections",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountId",
                table: "Connections");
        }
    }
}
