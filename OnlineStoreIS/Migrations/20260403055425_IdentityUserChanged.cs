using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineStoreIS.Migrations
{
    /// <inheritdoc />
    public partial class IdentityUserChanged : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ClientId",
                table: "ProductsClients",
                type: "text",
                nullable: false,
                comment: "Client identifier",
                oldClrType: typeof(string),
                oldType: "text",
                oldComment: "Category identifier");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "AspNetUsers",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Fullname",
                table: "AspNetUsers",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Fullname",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<string>(
                name: "ClientId",
                table: "ProductsClients",
                type: "text",
                nullable: false,
                comment: "Category identifier",
                oldClrType: typeof(string),
                oldType: "text",
                oldComment: "Client identifier");
        }
    }
}
