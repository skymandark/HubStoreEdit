using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class AddBranchTypeSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BranchTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "Name_Arab", "Name_Eng", "Notes", "UserDesc" },
                values: new object[] { 1, null, null, null, null, "مخزن", "Stock", null, null });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BranchTypes",
                keyColumn: "BaseId",
                keyValue: 1);
        }
    }
}
