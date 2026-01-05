using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class AddClientNationalityTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ClientNationalityId",
                table: "Clients",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ClientNationalities",
                columns: table => new
                {
                    BaseId = table.Column<int>(nullable: false),
                    NameArab = table.Column<string>(nullable: false),
                    NameEng = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(maxLength: 250, nullable: true),
                    DocHeaderId = table.Column<int>(nullable: true),
                    ActionType = table.Column<string>(maxLength: 1, nullable: true),
                    ActionDate = table.Column<DateTime>(nullable: true),
                    UserDesc = table.Column<string>(maxLength: 150, nullable: true),
                    Hide = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientNationalities", x => x.BaseId);
                });

            migrationBuilder.InsertData(
                table: "ClientNationalities",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[] { 1, null, null, null, null, "محلى", "Local", null, null });

            migrationBuilder.InsertData(
                table: "ClientNationalities",
                columns: new[] { "BaseId", "ActionDate", "ActionType", "DocHeaderId", "Hide", "NameArab", "NameEng", "Notes", "UserDesc" },
                values: new object[] { 2, null, null, null, null, "اجنبى", "Imported", null, null });

            migrationBuilder.CreateIndex(
                name: "IX_Clients_ClientNationalityId",
                table: "Clients",
                column: "ClientNationalityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_ClientNationalities_ClientNationalityId",
                table: "Clients",
                column: "ClientNationalityId",
                principalTable: "ClientNationalities",
                principalColumn: "BaseId",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clients_ClientNationalities_ClientNationalityId",
                table: "Clients");

            migrationBuilder.DropTable(
                name: "ClientNationalities");

            migrationBuilder.DropIndex(
                name: "IX_Clients_ClientNationalityId",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "ClientNationalityId",
                table: "Clients");
        }
    }
}
