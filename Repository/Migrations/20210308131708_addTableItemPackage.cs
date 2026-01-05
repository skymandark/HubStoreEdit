using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class addTableItemPackage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ItemPackages",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true),
                    ItemId = table.Column<int>(nullable: false),
                    Packagecount = table.Column<int>(nullable: false),
                    PackageId = table.Column<int>(nullable: false),
                    IsDefault = table.Column<bool>(nullable: false),
                    PackageTransactionTypeId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemPackages", x => x.BaseId);
                    table.ForeignKey(
                        name: "FK_ItemPackages_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemPackages_Packages_PackageId",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemPackages_packageTransactionTypes_PackageTransactionTypeId",
                        column: x => x.PackageTransactionTypeId,
                        principalTable: "packageTransactionTypes",
                        principalColumn: "BaseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemPackages_ItemId",
                table: "ItemPackages",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPackages_PackageId",
                table: "ItemPackages",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPackages_PackageTransactionTypeId",
                table: "ItemPackages",
                column: "PackageTransactionTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemPackages");
        }
    }
}
