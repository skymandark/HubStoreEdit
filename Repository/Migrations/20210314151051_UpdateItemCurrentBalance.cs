using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class UpdateItemCurrentBalance : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemCurrentBalances_Packages_PackageId",
                table: "ItemCurrentBalances");

            migrationBuilder.DropIndex(
                name: "IX_ItemCurrentBalances_PackageId",
                table: "ItemCurrentBalances");

            migrationBuilder.DropColumn(
                name: "PackageId",
                table: "ItemCurrentBalances");

            migrationBuilder.AddColumn<int>(
                name: "ItemPackageId",
                table: "ItemCurrentBalances",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ItemCurrentBalances_ItemPackageId",
                table: "ItemCurrentBalances",
                column: "ItemPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemCurrentBalances_ItemPackages_ItemPackageId",
                table: "ItemCurrentBalances",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemCurrentBalances_ItemPackages_ItemPackageId",
                table: "ItemCurrentBalances");

            migrationBuilder.DropIndex(
                name: "IX_ItemCurrentBalances_ItemPackageId",
                table: "ItemCurrentBalances");

            migrationBuilder.DropColumn(
                name: "ItemPackageId",
                table: "ItemCurrentBalances");

            migrationBuilder.AddColumn<int>(
                name: "PackageId",
                table: "ItemCurrentBalances",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ItemCurrentBalances_PackageId",
                table: "ItemCurrentBalances",
                column: "PackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemCurrentBalances_Packages_PackageId",
                table: "ItemCurrentBalances",
                column: "PackageId",
                principalTable: "Packages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
