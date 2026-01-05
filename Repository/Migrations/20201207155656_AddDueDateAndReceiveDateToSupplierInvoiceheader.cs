using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Repository.Migrations
{
    public partial class AddDueDateAndReceiveDateToSupplierInvoiceheader : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "SupplierInvoiceHeaders",
                type: "Date",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReceiveDate",
                table: "SupplierInvoiceHeaders",
                type: "Date",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "SupplierInvoiceHeaders");

            migrationBuilder.DropColumn(
                name: "ReceiveDate",
                table: "SupplierInvoiceHeaders");
        }
    }
}
