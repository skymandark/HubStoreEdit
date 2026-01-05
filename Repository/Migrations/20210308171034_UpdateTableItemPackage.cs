using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class UpdateTableItemPackage : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Packagecount",
                table: "ItemPackages",
                newName: "PackageCount");

            migrationBuilder.AddColumn<int>(
                name: "LevelId",
                table: "ItemPackages",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LevelId",
                table: "ItemPackages");

            migrationBuilder.RenameColumn(
                name: "PackageCount",
                table: "ItemPackages",
                newName: "Packagecount");
        }
    }
}
