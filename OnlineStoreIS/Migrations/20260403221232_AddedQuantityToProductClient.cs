using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineStoreIS.Migrations
{
    /// <inheritdoc />
    public partial class AddedQuantityToProductClient : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "ProductsClients",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ProductsClients_ProductId",
                table: "ProductsClients",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductsClients_ProductId",
                table: "ProductsClients");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "ProductsClients");
        }
    }
}
