using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class UpdateClientinvoiceDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientInvoiceDetails_Packages_PackageId",
                table: "ClientInvoiceDetails");

            migrationBuilder.DropIndex(
                name: "IX_ClientInvoiceDetails_PackageId",
                table: "ClientInvoiceDetails");

            migrationBuilder.DropColumn(
                name: "PackageId",
                table: "ClientInvoiceDetails");

            migrationBuilder.AddColumn<int>(
                name: "ItemPackageId",
                table: "ClientInvoiceDetails",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ClientInvoiceDetails_ItemPackageId",
                table: "ClientInvoiceDetails",
                column: "ItemPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientInvoiceDetails_ItemPackages_ItemPackageId",
                table: "ClientInvoiceDetails",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClientInvoiceDetails_ItemPackages_ItemPackageId",
                table: "ClientInvoiceDetails");

            migrationBuilder.DropIndex(
                name: "IX_ClientInvoiceDetails_ItemPackageId",
                table: "ClientInvoiceDetails");

            migrationBuilder.DropColumn(
                name: "ItemPackageId",
                table: "ClientInvoiceDetails");

            migrationBuilder.AddColumn<int>(
                name: "PackageId",
                table: "ClientInvoiceDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ClientInvoiceDetails_PackageId",
                table: "ClientInvoiceDetails",
                column: "PackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClientInvoiceDetails_Packages_PackageId",
                table: "ClientInvoiceDetails",
                column: "PackageId",
                principalTable: "Packages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
