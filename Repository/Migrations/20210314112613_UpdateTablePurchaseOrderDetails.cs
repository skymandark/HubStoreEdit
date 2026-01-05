using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class UpdateTablePurchaseOrderDetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrderDetails_Packages_PackageId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrderDetails_PackageId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropColumn(
                name: "PackageId",
                table: "PurchaseOrderDetails");

            migrationBuilder.AddColumn<int>(
                name: "ItemPackageId",
                table: "PurchaseOrderDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderDetails_ItemPackageId",
                table: "PurchaseOrderDetails",
                column: "ItemPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrderDetails_ItemPackages_ItemPackageId",
                table: "PurchaseOrderDetails",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrderDetails_ItemPackages_ItemPackageId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrderDetails_ItemPackageId",
                table: "PurchaseOrderDetails");

            migrationBuilder.DropColumn(
                name: "ItemPackageId",
                table: "PurchaseOrderDetails");

            migrationBuilder.AddColumn<int>(
                name: "PackageId",
                table: "PurchaseOrderDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderDetails_PackageId",
                table: "PurchaseOrderDetails",
                column: "PackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrderDetails_Packages_PackageId",
                table: "PurchaseOrderDetails",
                column: "PackageId",
                principalTable: "Packages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
