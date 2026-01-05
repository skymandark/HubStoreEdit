using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class UpdateClientCategory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ClientCategories",
                keyColumn: "BaseId",
                keyValue: 1,
                columns: new[] { "NameArab", "NameEng" },
                values: new object[] { "توريدات", "Supplies" });

            migrationBuilder.UpdateData(
                table: "ClientCategories",
                keyColumn: "BaseId",
                keyValue: 2,
                columns: new[] { "NameArab", "NameEng" },
                values: new object[] { "وكلاء", "Agents" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "ClientCategories",
                keyColumn: "BaseId",
                keyValue: 1,
                columns: new[] { "NameArab", "NameEng" },
                values: new object[] { "شركة", "Company" });

            migrationBuilder.UpdateData(
                table: "ClientCategories",
                keyColumn: "BaseId",
                keyValue: 2,
                columns: new[] { "NameArab", "NameEng" },
                values: new object[] { "صيدلية", "Pharmacy" });
        }
    }
}
