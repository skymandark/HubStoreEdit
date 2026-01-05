using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class UpdateStockOutReturnDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockOutReturnDetails_Packages_PackageId",
                table: "StockOutReturnDetails");

            migrationBuilder.DropIndex(
                name: "IX_StockOutReturnDetails_PackageId",
                table: "StockOutReturnDetails");

            migrationBuilder.DropColumn(
                name: "PackageId",
                table: "StockOutReturnDetails");

            migrationBuilder.AddColumn<int>(
                name: "ItemPackageId",
                table: "StockOutReturnDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_StockOutReturnDetails_ItemPackageId",
                table: "StockOutReturnDetails",
                column: "ItemPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockOutReturnDetails_ItemPackages_ItemPackageId",
                table: "StockOutReturnDetails",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockOutReturnDetails_ItemPackages_ItemPackageId",
                table: "StockOutReturnDetails");

            migrationBuilder.DropIndex(
                name: "IX_StockOutReturnDetails_ItemPackageId",
                table: "StockOutReturnDetails");

            migrationBuilder.DropColumn(
                name: "ItemPackageId",
                table: "StockOutReturnDetails");

            migrationBuilder.AddColumn<int>(
                name: "PackageId",
                table: "StockOutReturnDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_StockOutReturnDetails_PackageId",
                table: "StockOutReturnDetails",
                column: "PackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockOutReturnDetails_Packages_PackageId",
                table: "StockOutReturnDetails",
                column: "PackageId",
                principalTable: "Packages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
