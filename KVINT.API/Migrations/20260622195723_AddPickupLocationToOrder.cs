using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KVINT.API.Migrations
{
    /// <inheritdoc />
    public partial class AddPickupLocationToOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PickupLocationId",
                table: "Orders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_PickupLocationId",
                table: "Orders",
                column: "PickupLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_StoreLocations_PickupLocationId",
                table: "Orders",
                column: "PickupLocationId",
                principalTable: "StoreLocations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_StoreLocations_PickupLocationId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_PickupLocationId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PickupLocationId",
                table: "Orders");
        }
    }
}
