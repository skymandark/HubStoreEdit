using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class updateTableStockInDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockInDetails_Packages_PackageId",
                table: "StockInDetails");

            migrationBuilder.DropIndex(
                name: "IX_StockInDetails_PackageId",
                table: "StockInDetails");

            migrationBuilder.DropColumn(
                name: "PackageId",
                table: "StockInDetails");

            migrationBuilder.AddColumn<int>(
                name: "ItemPackageId",
                table: "StockInDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_StockInDetails_ItemPackageId",
                table: "StockInDetails",
                column: "ItemPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockInDetails_ItemPackages_ItemPackageId",
                table: "StockInDetails",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockInDetails_ItemPackages_ItemPackageId",
                table: "StockInDetails");

            migrationBuilder.DropIndex(
                name: "IX_StockInDetails_ItemPackageId",
                table: "StockInDetails");

            migrationBuilder.DropColumn(
                name: "ItemPackageId",
                table: "StockInDetails");

            migrationBuilder.AddColumn<int>(
                name: "PackageId",
                table: "StockInDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_StockInDetails_PackageId",
                table: "StockInDetails",
                column: "PackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockInDetails_Packages_PackageId",
                table: "StockInDetails",
                column: "PackageId",
                principalTable: "Packages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
