using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class addTablePackageTransactionTypes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "packageTransactionTypes",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true),
                    NameArab = table.Column<string>(maxLength: 100, nullable: false),
                    NameEng = table.Column<string>(maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_packageTransactionTypes", x => x.BaseId);
                });

            migrationBuilder.InsertData(
                table: "packageTransactionTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[] { 1, null, null, null, null, "شراء", "buy", null, null });

            migrationBuilder.InsertData(
                table: "packageTransactionTypes",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[] { 2, null, null, null, null, "بيع", "sell", null, null });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "packageTransactionTypes");
        }
    }
}
