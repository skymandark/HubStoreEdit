using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class updateItemCost : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemCosts_ItemPackages_ItemPackageId",
                table: "ItemCosts");

            migrationBuilder.DropIndex(
                name: "IX_ItemCosts_ItemPackageId",
                table: "ItemCosts");

            migrationBuilder.DropColumn(
                name: "ItemPackageId",
                table: "ItemCosts");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ItemPackageId",
                table: "ItemCosts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ItemCosts_ItemPackageId",
                table: "ItemCosts",
                column: "ItemPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemCosts_ItemPackages_ItemPackageId",
                table: "ItemCosts",
                column: "ItemPackageId",
                principalTable: "ItemPackages",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
