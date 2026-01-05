using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class UpdateStockInReturnDetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockInReturnDetails_Packages_PackageId",
                table: "StockInReturnDetails");

            migrationBuilder.DropIndex(
                name: "IX_StockInReturnDetails_PackageId",
                table: "StockInReturnDetails");

            migrationBuilder.DropColumn(
                name: "PackageId",
                table: "StockInReturnDetails");

            migrationBuilder.AddColumn<int>(
                name: "ItemPackageId",
                table: "StockInReturnDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_StockInReturnDetails_ItemPackageId",
                table: "StockInReturnDetails",
                column: "ItemPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockInReturnDetails_ItemPackages_ItemPackageId",
                table: "StockInReturnDetails",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockInReturnDetails_ItemPackages_ItemPackageId",
                table: "StockInReturnDetails");

            migrationBuilder.DropIndex(
                name: "IX_StockInReturnDetails_ItemPackageId",
                table: "StockInReturnDetails");

            migrationBuilder.DropColumn(
                name: "ItemPackageId",
                table: "StockInReturnDetails");

            migrationBuilder.AddColumn<int>(
                name: "PackageId",
                table: "StockInReturnDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_StockInReturnDetails_PackageId",
                table: "StockInReturnDetails",
                column: "PackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockInReturnDetails_Packages_PackageId",
                table: "StockInReturnDetails",
                column: "PackageId",
                principalTable: "Packages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
