using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class UpdateSupplierInvoiceDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupplierInvoiceDetails_Packages_PackageId",
                table: "SupplierInvoiceDetails");

            migrationBuilder.DropIndex(
                name: "IX_SupplierInvoiceDetails_PackageId",
                table: "SupplierInvoiceDetails");

            migrationBuilder.DropColumn(
                name: "PackageId",
                table: "SupplierInvoiceDetails");

            migrationBuilder.AddColumn<int>(
                name: "ItemPackageId",
                table: "SupplierInvoiceDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoiceDetails_ItemPackageId",
                table: "SupplierInvoiceDetails",
                column: "ItemPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierInvoiceDetails_ItemPackages_ItemPackageId",
                table: "SupplierInvoiceDetails",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupplierInvoiceDetails_ItemPackages_ItemPackageId",
                table: "SupplierInvoiceDetails");

            migrationBuilder.DropIndex(
                name: "IX_SupplierInvoiceDetails_ItemPackageId",
                table: "SupplierInvoiceDetails");

            migrationBuilder.DropColumn(
                name: "ItemPackageId",
                table: "SupplierInvoiceDetails");

            migrationBuilder.AddColumn<int>(
                name: "PackageId",
                table: "SupplierInvoiceDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierInvoiceDetails_PackageId",
                table: "SupplierInvoiceDetails",
                column: "PackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierInvoiceDetails_Packages_PackageId",
                table: "SupplierInvoiceDetails",
                column: "PackageId",
                principalTable: "Packages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
