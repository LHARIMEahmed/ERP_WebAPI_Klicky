using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP_WebAPI.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EditingEntitieDepartment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departements_Employees_ManagerId",
                table: "Departements");

            migrationBuilder.AlterColumn<Guid>(
                name: "ManagerId",
                table: "Departements",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_Departements_Employees_ManagerId",
                table: "Departements",
                column: "ManagerId",
                principalTable: "Employees",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departements_Employees_ManagerId",
                table: "Departements");

            migrationBuilder.AlterColumn<Guid>(
                name: "ManagerId",
                table: "Departements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Departements_Employees_ManagerId",
                table: "Departements",
                column: "ManagerId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
