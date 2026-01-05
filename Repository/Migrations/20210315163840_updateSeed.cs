using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class updateSeed : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "packageTransactionTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[] { 3, null, null, null, null, "بيع و شراء", "sell and buy", null, null });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "packageTransactionTypes",
                keyColumn: "BaseId",
                keyValue: 3);
        }
    }
}
