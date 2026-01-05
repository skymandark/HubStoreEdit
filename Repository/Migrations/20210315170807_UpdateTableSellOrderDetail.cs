using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class UpdateTableSellOrderDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SellOrderDetails_Packages_PackageId",
                table: "SellOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_SellOrderDetails_PackageId",
                table: "SellOrderDetails");

            migrationBuilder.DropColumn(
                name: "PackageId",
                table: "SellOrderDetails");

            migrationBuilder.AddColumn<int>(
                name: "ItemPackageId",
                table: "SellOrderDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SellOrderDetails_ItemPackageId",
                table: "SellOrderDetails",
                column: "ItemPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_SellOrderDetails_ItemPackages_ItemPackageId",
                table: "SellOrderDetails",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SellOrderDetails_ItemPackages_ItemPackageId",
                table: "SellOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_SellOrderDetails_ItemPackageId",
                table: "SellOrderDetails");

            migrationBuilder.DropColumn(
                name: "ItemPackageId",
                table: "SellOrderDetails");

            migrationBuilder.AddColumn<int>(
                name: "PackageId",
                table: "SellOrderDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SellOrderDetails_PackageId",
                table: "SellOrderDetails",
                column: "PackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_SellOrderDetails_Packages_PackageId",
                table: "SellOrderDetails",
                column: "PackageId",
                principalTable: "Packages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
