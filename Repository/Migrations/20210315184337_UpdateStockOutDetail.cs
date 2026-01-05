using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class UpdateStockOutDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockOutDetails_Packages_PackageId",
                table: "StockOutDetails");

            migrationBuilder.DropIndex(
                name: "IX_StockOutDetails_PackageId",
                table: "StockOutDetails");

            migrationBuilder.DropColumn(
                name: "PackageId",
                table: "StockOutDetails");

            migrationBuilder.AddColumn<int>(
                name: "ItemPackageId",
                table: "StockOutDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_StockOutDetails_ItemPackageId",
                table: "StockOutDetails",
                column: "ItemPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockOutDetails_ItemPackages_ItemPackageId",
                table: "StockOutDetails",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockOutDetails_ItemPackages_ItemPackageId",
                table: "StockOutDetails");

            migrationBuilder.DropIndex(
                name: "IX_StockOutDetails_ItemPackageId",
                table: "StockOutDetails");

            migrationBuilder.DropColumn(
                name: "ItemPackageId",
                table: "StockOutDetails");

            migrationBuilder.AddColumn<int>(
                name: "PackageId",
                table: "StockOutDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_StockOutDetails_PackageId",
                table: "StockOutDetails",
                column: "PackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_StockOutDetails_Packages_PackageId",
                table: "StockOutDetails",
                column: "PackageId",
                principalTable: "Packages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
