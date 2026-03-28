using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nexus_Service_Marketing.Migrations
{
    /// <inheritdoc />
    public partial class AddConnectionToOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Connections_OrderId",
                table: "Connections");

            migrationBuilder.CreateIndex(
                name: "IX_Connections_OrderId",
                table: "Connections",
                column: "OrderId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Connections_OrderId",
                table: "Connections");

            migrationBuilder.CreateIndex(
                name: "IX_Connections_OrderId",
                table: "Connections",
                column: "OrderId");
        }
    }
}
